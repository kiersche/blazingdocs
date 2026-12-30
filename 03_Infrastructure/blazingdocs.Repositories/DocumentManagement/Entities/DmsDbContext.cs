using Microsoft.EntityFrameworkCore;

namespace blazingdocs.core.Model;

public class DmsDbContext : DbContext, IDmsDbContext
{
    public DbSet<Category> Categories { get; set; } = null!;
    public DbSet<Document> Documents { get; set; } = null!;
    public DbSet<DocumentType> DocumentTypes { get; set; } = null!;
    public DbSet<DocumentTypePropertyField> DocumentTypePropertyFields => Set<DocumentTypePropertyField>();
    public DbSet<PropertyFieldOverride> PropertyFieldOverrides => Set<PropertyFieldOverride>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        DocumentSchema.ConfigureDocumentSchema(modelBuilder);
    }
    public DbSet<File> Files { get; set; } = null!;
    public DbSet<PhysicalDocument> PhysicalDocuments { get; set; } = null!;
    public DbSet<PhysicalDocumentContainer> PhysicalDocumentContainers { get; set; } = null!;
    public DbSet<Property> Properties { get; set; } = null!;
    public DbSet<PropertyField> PropertyFields { get; set; } = null!;
    public DbSet<PropertyValue> PropertyValues { get; set; } = null!;

    public DmsDbContext() { }

    public DmsDbContext(DbContextOptions<DmsDbContext> options) : base(options)
    { }
}
