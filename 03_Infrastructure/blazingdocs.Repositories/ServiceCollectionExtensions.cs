using blazingdocs.core.Model;
using blazingdocs.Domain;
using blazingdocs.Repositories.Files;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace blazingdocs.Repositories;

public static class ServiceCollectionExtensions
{
    public static void AddRepositories(this IServiceCollection services, string? connectionString)
    {
        services.AddDbContext<DmsDbContext>(options => options.UseNpgsql(
            connectionString ?? throw new System.InvalidOperationException("Configure ConnectionStrings:Blazingdocs to use PostgreSQL.")));
        services.AddScoped<IDmsDbContext>(provider => provider.GetRequiredService<DmsDbContext>());
        services.AddScoped<IDocumentRepository, DocumentRepository>();
        services.AddScoped<IDocumentTypeRepository, DocumentTypeRepository>();
        services.AddScoped<IPropertyFieldRepository, PropertyFieldRepository>();
        services.AddScoped<IDocumentTypePropertyFieldRepository, DocumentTypePropertyFieldRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IPhysicalDocumentContainerRepository, PhysicalDocumentContainerRepository>();
        services.AddTransient<IFileRepository, FileRepository>();
    }
}
