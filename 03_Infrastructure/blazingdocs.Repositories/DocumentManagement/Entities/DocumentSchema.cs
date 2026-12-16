using Microsoft.EntityFrameworkCore;

namespace blazingdocs.core.Model;

internal static class DocumentSchema
{
    public const int Root = 1, Correspondence = 2, Invoice = 3;
    public const int Title = 1, DocumentDate = 2, Notes = 3;
    private const int Sender = 4, Recipient = 5;
    private const int FirstCustomId = 100;

    public static void Configure(ModelBuilder model)
    {
        var types = model.Entity<DocumentType>();
        types.Property(t => t.DocumentTypeId).HasIdentityOptions(startValue: FirstCustomId);
        types.ToTable(t => t.HasCheckConstraint("CK_DocumentTypes_Root",
            """("DocumentTypeId" = 1) = ("ParentId" IS NULL) AND "DocumentTypeId" IS DISTINCT FROM "ParentId" """));
        types.HasData(
            new DocumentType { DocumentTypeId = Root, Name = "Dokument" },
            new DocumentType { DocumentTypeId = Correspondence, Name = "Korrespondenz", ParentId = Root },
            new DocumentType { DocumentTypeId = Invoice, Name = "Rechnung", ParentId = Correspondence },
            new DocumentType { DocumentTypeId = 4, Name = "Vertrag", ParentId = Root },
            new DocumentType { DocumentTypeId = 5, Name = "Zeugnis", ParentId = Root });

        var fields = model.Entity<PropertyField>();
        fields.Property(f => f.PropertyFieldId).HasIdentityOptions(startValue: FirstCustomId);
        fields.HasOne<DocumentType>().WithMany(t => t.PropertyFields)
            .HasForeignKey(f => f.DocumentTypeId).OnDelete(DeleteBehavior.Restrict);
        fields.HasData(
            Field(Title, Root, "Titel", 10),
            Field(DocumentDate, Root, "Dokumentdatum", 20, PropertyType.Date),
            Field(Notes, Root, "Notizen", 1000),
            Field(Sender, Correspondence, "Absender", 30),
            Field(Recipient, Correspondence, "Empfänger", 40),
            Field(6, Invoice, "Rechnungsnummer", 50, recommended: true),
            Field(7, Invoice, "Rechnungsbetrag", 60, PropertyType.Money, true),
            Field(8, Invoice, "Fälligkeitsdatum", 70, PropertyType.Date),
            Field(9, 4, "Vertragsnummer", 30),
            Field(10, 4, "Vertragsbeginn", 40, PropertyType.Date),
            Field(11, 4, "Vertragsende", 50, PropertyType.Date),
            Field(12, 5, "Aussteller", 30));

        var overrides = model.Entity<PropertyFieldOverride>();
        overrides.HasKey(o => new { o.DocumentTypeId, o.PropertyFieldId });
        overrides.HasOne<DocumentType>().WithMany().HasForeignKey(o => o.DocumentTypeId);
        overrides.HasOne<PropertyField>().WithMany().HasForeignKey(o => o.PropertyFieldId);
        overrides.HasData(
            new PropertyFieldOverride { DocumentTypeId = Invoice, PropertyFieldId = DocumentDate,
                Name = "Rechnungsdatum", IsRecommended = true, DisplayOrder = 35 },
            new PropertyFieldOverride { DocumentTypeId = Invoice, PropertyFieldId = Sender,
                Name = "Rechnungssteller", IsRecommended = true },
            new PropertyFieldOverride { DocumentTypeId = Invoice, PropertyFieldId = Recipient,
                Name = "Rechnungsempfänger" });

        model.Entity<Property>().HasIndex(p => new { p.DocumentId, p.PropertyFieldId }).IsUnique();
        model.Entity<Document>().Property(d => d.Modified).IsConcurrencyToken();
    }

    private static PropertyField Field(int id, int owner, string name, int order,
        PropertyType type = PropertyType.Text, bool recommended = false) => new()
    {
        PropertyFieldId = id, DocumentTypeId = owner, Name = name,
        DisplayOrder = order, PropertyType = type, IsRecommended = recommended
    };
}
