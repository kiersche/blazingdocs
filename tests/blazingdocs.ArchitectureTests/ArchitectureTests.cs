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

        Require(typeof(DocumentTypesController).GetCustomAttribute<RouteAttribute>()?.Template == "api/document-types",
            "Document types need their own resource route.");
        Require(typeof(DocumentsController).GetMethod("GetDocumentTypesAsync") is null,
            "Document types belong to DocumentTypesController.");
        Require(typeof(UpdateDocumentMetadataRequestContract).GetProperty("IsDocumentReviewed") is null,
            "A metadata update must preserve review status.");

        foreach (var controller in Server.GetTypes().Where(type => type.IsSubclassOf(typeof(ControllerBase))))
        {
            foreach (var parameter in controller.GetConstructors().SelectMany(ctor => ctor.GetParameters()))
            {
                var dependency = parameter.ParameterType;
                Require(dependency.IsInterface && dependency.Assembly == Application &&
                    dependency.Name.EndsWith("ApplicationService"), $"{controller.Name} injects {dependency.Name}");
            }
        }

        foreach (var assembly in new[] { Domain, Application, Infrastructure, Contracts, Server })
        {
            foreach (var type in assembly.GetTypes().Where(type => !type.IsDefined(typeof(CompilerGeneratedAttribute))
                && !typeof(Microsoft.AspNetCore.Mvc.Razor.IRazorPage).IsAssignableFrom(type)))
            {
                CheckServiceInterface(type);
                CheckMapping(type);
                foreach (var method in type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic |
                    BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static))
                {
                    if (assembly == Domain)
                        Require(method.Name != "op_Implicit", $"Implicit conversion on {type.FullName}");
                    if (method.IsDefined(typeof(CompilerGeneratedAttribute))) continue;
                    if (!typeof(Task).IsAssignableFrom(method.ReturnType) && method.ReturnType != typeof(ValueTask)
                        && !(method.ReturnType.IsGenericType && method.ReturnType.GetGenericTypeDefinition() == typeof(ValueTask<>)))
                        continue;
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
        foreach (var reference in assembly.GetReferencedAssemblies())
            if (reference.Name!.StartsWith("blazingdocs."))
                Require(allowed.Any(item => item.GetName().Name == reference.Name),
                    $"{assembly.GetName().Name} references {reference.Name}");
    }

    private static void CheckServiceInterface(Type type)
    {
        var applicationService = type.Name.EndsWith("ApplicationService");
        if (!applicationService && !type.Name.EndsWith("Repository") && !type.Name.EndsWith("Gateway")) return;
        var interfaceAssembly = applicationService ? Application : Domain;
        if (type.IsInterface)
            Require(type.Assembly == interfaceAssembly, $"Wrong layer for {type.Name}");
        else
            Require(type.GetInterfaces().Any(contract => contract.Name == "I" + type.Name &&
                contract.Assembly == interfaceAssembly), $"Missing interface for {type.Name}");
    }

    private static void CheckMapping(Type type)
    {
        var entity = type.Namespace == "blazingdocs.core.Model" && type.IsClass &&
            !type.IsAbstract && type.Name != "DmsDbContext";
        if (!entity && !type.Name.EndsWith("Dto") && !type.Name.EndsWith("Contract")) return;
        var assembler = Infrastructure.GetType($"blazingdocs.Repositories.{type.Name}Assembler");
        var mapper = assembler ?? type;
        Require(mapper.GetMethods().Any(method => method.Name == "ToDomain" &&
            method.IsStatic == (assembler != null)), $"Missing ToDomain for {type.Name}");
        Require(mapper.GetMethods().Any(method => method.Name == "FromDomain" && method.IsStatic &&
            method.ReturnType == type), $"Missing FromDomain for {type.Name}");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
