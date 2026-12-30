using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace blazingdocs.core.Model;

public interface IDmsDbContext
{
    Microsoft.EntityFrameworkCore.Infrastructure.DatabaseFacade Database { get; }
    DbSet<Category> Categories { get; }
    DbSet<Document> Documents { get; }
    DbSet<DocumentType> DocumentTypes { get; }
    DbSet<DocumentTypePropertyField> DocumentTypePropertyFields { get; }
    DbSet<PropertyFieldOverride> PropertyFieldOverrides { get; }
    DbSet<File> Files { get; }
    DbSet<PhysicalDocument> PhysicalDocuments { get; }
    DbSet<PhysicalDocumentContainer> PhysicalDocumentContainers { get; }
    DbSet<Property> Properties { get; }
    DbSet<PropertyField> PropertyFields { get; }
    DbSet<PropertyValue> PropertyValues { get; }

    EntityEntry<TEntity> Entry<TEntity>(TEntity entity) where TEntity : class;
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
