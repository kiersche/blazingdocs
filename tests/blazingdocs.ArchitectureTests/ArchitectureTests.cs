using System.Reflection;
using System.Runtime.CompilerServices;
using blazingdocs.ApplicationServices.Documents;
using blazingdocs.Contracts.Documents;
using blazingdocs.Domain;
using blazingdocs.UI.Server.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace blazingdocs.ArchitectureTests;

internal static class ArchitectureTests
{
    private static readonly Assembly Domain = typeof(IDocumentRepository).Assembly;
    private static readonly Assembly Application = typeof(IDocumentApplicationService).Assembly;
    private static readonly Assembly Contracts = typeof(DocumentResponseContract).Assembly;
    private static readonly Assembly Infrastructure = typeof(Repositories.ServiceCollectionExtensions).Assembly;
    private static readonly Assembly Server = typeof(DocumentsController).Assembly;

    public static void Main()
    {
        CheckReferences(Domain);
        CheckReferences(Application, Domain);
        CheckReferences(Infrastructure, Domain);
        CheckReferences(Contracts, Domain);

        Require(typeof(PropertyFieldsController).GetCustomAttribute<RouteAttribute>()?.Template == "api/property-fields",
            "Field definitions need their own resource route.");
        Require(typeof(DocumentTypePropertyFieldsController).GetCustomAttribute<RouteAttribute>()?.Template ==
            "api/document-types/{documentTypeId:int}/property-fields", "Assignments belong to a document type.");
        Require(typeof(DocumentTypesController).GetCustomAttribute<RouteAttribute>()?.Template == "api/document-types",
            "Document types need their own resource route.");
        Require(typeof(DocumentsController).GetMethod("GetDocumentTypesAsync") is null,
            "Document types belong to DocumentTypesController.");
        Require(typeof(UpdateDocumentMetadataRequestContract).GetProperty("IsDocumentReviewed") is null,
            "A metadata update must preserve review status.");

        foreach (Type controller in Server.GetTypes().Where(type => type.IsSubclassOf(typeof(ControllerBase))))
        {
            RouteAttribute? route = controller.GetCustomAttribute<RouteAttribute>();
            Require(route is not null && System.Text.RegularExpressions.Regex.IsMatch(route.Template,
                @"^api/[a-z]+(-[a-z]+)*s(/\{[a-zA-Z]+:int\}/[a-z]+(-[a-z]+)*s)*$"),
                $"{controller.Name} must use a plural resource route in kebab-case.");
            foreach (MethodInfo action in controller.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly))
            {
                foreach (ParameterInfo parameter in action.GetParameters().Where(item => item.ParameterType.Assembly == Contracts))
                {
                    Require(parameter.ParameterType.Name.EndsWith("RequestContract"), $"{action.Name} needs a request contract.");
                }

                Type result = action.ReturnType;
                while (result.IsGenericType && (result.GetGenericTypeDefinition() == typeof(Task<>) ||
                    result.GetGenericTypeDefinition() == typeof(ActionResult<>)))
                {
                    result = result.GetGenericArguments()[0];
                }

                if (result.Assembly == Contracts)
                {
                    Require(result.Name.EndsWith("ResponseContract"), $"{action.Name} needs a response contract.");
                }

                if (action.Name.StartsWith("Create"))
                {
                    Require(action.IsDefined(typeof(HttpPostAttribute)), $"{action.Name} must use POST.");
                }

                if (action.Name.StartsWith("Update") && !action.Name.EndsWith("AndReviewAsync"))
                {
                    Require(action.IsDefined(typeof(HttpPutAttribute)), $"{action.Name} must use PUT.");
                }

                if (action.Name.StartsWith("Query"))
                {
                    Require(action.GetCustomAttribute<HttpPostAttribute>()?.Template == "query",
                        $"{action.Name} must use POST on the query subroute.");
                }
            }

            foreach (ParameterInfo parameter in controller.GetConstructors().SelectMany(ctor => ctor.GetParameters()))
            {
                Type dependency = parameter.ParameterType;
                Require(dependency.IsInterface && dependency.Assembly == Application &&
                    dependency.Name.EndsWith("ApplicationService"), $"{controller.Name} injects {dependency.Name}");
            }
        }

        foreach (Assembly assembly in new[] { Domain, Application, Infrastructure, Contracts, Server })
        {
            foreach (Type type in assembly.GetTypes().Where(type => !type.IsDefined(typeof(CompilerGeneratedAttribute))
                && !typeof(Microsoft.AspNetCore.Mvc.Razor.IRazorPage).IsAssignableFrom(type)))
            {
                CheckServiceInterface(type);
                CheckMapping(type);
                foreach (MethodInfo method in type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic |
                    BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static))
                {
                    if (assembly == Domain)
                    {
                        Require(method.Name != "op_Implicit", $"Implicit conversion on {type.FullName}");
                    }

                    if (method.IsDefined(typeof(CompilerGeneratedAttribute)))
                    {
                        continue;
                    }

                    if (!typeof(Task).IsAssignableFrom(method.ReturnType) && method.ReturnType != typeof(ValueTask)
                        && !(method.ReturnType.IsGenericType && method.ReturnType.GetGenericTypeDefinition() == typeof(ValueTask<>)))
                    {
                        continue;
                    }

                    Require(method.Name.EndsWith("Async"), $"{type.Name}.{method.Name} needs Async suffix");
                    Require(method.GetParameters().LastOrDefault()?.ParameterType == typeof(CancellationToken),
                        $"{type.Name}.{method.Name} needs a final CancellationToken");
                }
            }
        }

        Console.WriteLine("Architecture tests passed.");
    }

    private static void CheckReferences(Assembly assembly, params Assembly[] allowed)
    {
        foreach (AssemblyName reference in assembly.GetReferencedAssemblies())
        {
            if (reference.Name!.StartsWith("blazingdocs."))
            {
                Require(allowed.Any(item => item.GetName().Name == reference.Name),
                    $"{assembly.GetName().Name} references {reference.Name}");
            }
        }
    }

    private static void CheckServiceInterface(Type type)
    {
        bool applicationService = type.Name.EndsWith("ApplicationService");
        if (!applicationService && !type.Name.EndsWith("Repository") && !type.Name.EndsWith("Gateway"))
        {
            return;
        }

        Assembly interfaceAssembly = applicationService ? Application : Domain;
        if (type.IsInterface)
        {
            Require(type.Assembly == interfaceAssembly, $"Wrong layer for {type.Name}");
        }
        else
        {
            Require(type.GetInterfaces().Any(contract => contract.Name == "I" + type.Name &&
                contract.Assembly == interfaceAssembly), $"Missing interface for {type.Name}");
        }
    }

    private static void CheckMapping(Type type)
    {
        bool entity = type.Namespace == "blazingdocs.core.Model" && type.IsClass &&
            !type.IsAbstract && type.Name != "DmsDbContext";
        if (!entity && !type.Name.EndsWith("Dto") && !type.Name.EndsWith("Contract"))
        {
            return;
        }

        Type? assembler = Infrastructure.GetType($"blazingdocs.Repositories.{type.Name}Assembler");
        Type mapper = assembler ?? type;
        Require(mapper.GetMethods().Any(method => method.Name == "ToDomain" &&
            method.IsStatic == (assembler != null)), $"Missing ToDomain for {type.Name}");
        Require(mapper.GetMethods().Any(method => method.Name == "FromDomain" && method.IsStatic &&
            method.ReturnType == type), $"Missing FromDomain for {type.Name}");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }
}
