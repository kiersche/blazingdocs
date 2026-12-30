using blazingdocs.ApplicationServices.Documents;
using blazingdocs.ApplicationServices.DocumentTypes;
using blazingdocs.Domain;
using Microsoft.Extensions.DependencyInjection;

namespace blazingdocs.ApplicationServices;

public static class ServiceCollectionExtensions
{
    public static void AddApplicationServices(this IServiceCollection services)
    {
        services.AddTransient<IDateTimeProvider, DateTimeProvider>();
        services.AddScoped<IDocumentApplicationService, DocumentApplicationService>();
        services.AddScoped<IDocumentImportApplicationService, DocumentImportApplicationService>();
        services.AddScoped<IDocumentTypeApplicationService, DocumentTypeApplicationService>();
        services.AddScoped<IPropertyFieldApplicationService, PropertyFieldApplicationService>();
        services.AddScoped<IDocumentTypePropertyFieldApplicationService, DocumentTypePropertyFieldApplicationService>();
        services.AddScoped<Categories.ICategoryApplicationService, Categories.CategoryApplicationService>();
        services.AddScoped<PhysicalDocuments.IPhysicalDocumentContainerApplicationService, PhysicalDocuments.PhysicalDocumentContainerApplicationService>();
    }
}
