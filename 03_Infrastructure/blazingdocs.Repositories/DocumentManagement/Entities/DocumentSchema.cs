using System;
using blazingdocs.Domain.Propertys;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace blazingdocs.core.Model;

internal static class DocumentSchema
{
    public const int Root = 1, Correspondence = 2, Invoice = 3;
    public const int Title = PropertyFieldId.Title;
    public const int DocumentDate = PropertyFieldId.DocumentDate;
    public const int Notes = PropertyFieldId.Notes;
    private const int Sender = 4, Recipient = 5;
    private const int FirstCustomId = 100;

    public static void ConfigureDocumentSchema(ModelBuilder model)
    {
        model.Entity<PhysicalDocumentContainer>().Property(container => container.Icon)
            .HasDefaultValue(Domain.PhysicalDocuments.PhysicalDocumentContainerIcon.Default);

        EntityTypeBuilder<DocumentType> documentTypes = model.Entity<DocumentType>();
        documentTypes.Property(t => t.DocumentTypeId).HasIdentityOptions(startValue: FirstCustomId);
        documentTypes.ToTable(t => t.HasCheckConstraint("CK_DocumentTypes_Root",
            """("DocumentTypeId" = 1) = ("ParentId" IS NULL) AND "DocumentTypeId" IS DISTINCT FROM "ParentId" """));
        documentTypes.HasData(
            new DocumentType { DocumentTypeId = Root, DocumentTypeName = "Dokument" },
            new DocumentType { DocumentTypeId = Correspondence, DocumentTypeName = "Korrespondenz", ParentDocumentTypeId = Root },
            new DocumentType { DocumentTypeId = Invoice, DocumentTypeName = "Rechnung", ParentDocumentTypeId = Correspondence },
            new DocumentType { DocumentTypeId = 4, DocumentTypeName = "Vertrag", ParentDocumentTypeId = Root },
            new DocumentType { DocumentTypeId = 5, DocumentTypeName = "Zeugnis", ParentDocumentTypeId = Root });

        EntityTypeBuilder<PropertyField> propertyFields = model.Entity<PropertyField>();
        propertyFields.Property(f => f.PropertyFieldId).HasIdentityOptions(startValue: FirstCustomId);
        propertyFields.Property<string>("NormalizedName")
            .HasComputedColumnSql("lower(btrim(\"Name\"))", stored: true);
        propertyFields.HasIndex("NormalizedName").IsUnique();
        propertyFields.HasData(
            CreatePropertyField(Title, "Titel"),
            CreatePropertyField(DocumentDate, "Dokumentdatum", PropertyType.Date),
            CreatePropertyField(Notes, "Notizen"),
            CreatePropertyField(Sender, "Absender"),
            CreatePropertyField(Recipient, "Empfänger"),
            CreatePropertyField(6, "Rechnungsnummer"),
            CreatePropertyField(7, "Rechnungsbetrag", PropertyType.Money),
            CreatePropertyField(8, "Fälligkeitsdatum", PropertyType.Date),
            CreatePropertyField(9, "Vertragsnummer"),
            CreatePropertyField(10, "Vertragsbeginn", PropertyType.Date),
            CreatePropertyField(11, "Vertragsende", PropertyType.Date),
            CreatePropertyField(12, "Aussteller"));

        documentTypes.HasMany(type => type.PropertyFields).WithMany(field => field.DocumentTypes)
            .UsingEntity<DocumentTypePropertyField>(
                link => link.HasOne(item => item.PropertyField).WithMany(field => field.DocumentTypePropertyFields)
                    .HasForeignKey(item => item.PropertyFieldId).OnDelete(DeleteBehavior.Restrict),
                link => link.HasOne(item => item.DocumentType).WithMany(type => type.DocumentTypePropertyFields)
                    .HasForeignKey(item => item.DocumentTypeId).OnDelete(DeleteBehavior.Restrict),
                link => link.HasKey(item => new { item.DocumentTypeId, item.PropertyFieldId }));
        model.Entity<DocumentTypePropertyField>().HasData(
            CreateAssignment(Root, Title, 10),
            CreateAssignment(Root, DocumentDate, 20),
            CreateAssignment(Root, Notes, 1000),
            CreateAssignment(Correspondence, Sender, 30),
            CreateAssignment(Correspondence, Recipient, 40),
            CreateAssignment(Invoice, 6, 50, true),
            CreateAssignment(Invoice, 7, 60, true),
            CreateAssignment(Invoice, 8, 70),
            CreateAssignment(4, 9, 30),
            CreateAssignment(4, 10, 40),
            CreateAssignment(4, 11, 50),
            CreateAssignment(5, 12, 30));

        EntityTypeBuilder<PropertyFieldOverride> fieldOverrides = model.Entity<PropertyFieldOverride>();
        fieldOverrides.HasKey(o => new { o.DocumentTypeId, o.PropertyFieldId });
        fieldOverrides.HasOne<DocumentType>().WithMany().HasForeignKey(o => o.DocumentTypeId);
        fieldOverrides.HasOne<PropertyField>().WithMany().HasForeignKey(o => o.PropertyFieldId);
        fieldOverrides.HasData(
            new PropertyFieldOverride { DocumentTypeId = Invoice, PropertyFieldId = DocumentDate,
                PropertyFieldName = "Rechnungsdatum", IsRecommended = true, DisplayOrder = 35 },
            new PropertyFieldOverride { DocumentTypeId = Invoice, PropertyFieldId = Sender,
                PropertyFieldName = "Rechnungssteller", IsRecommended = true },
            new PropertyFieldOverride { DocumentTypeId = Invoice, PropertyFieldId = Recipient,
                PropertyFieldName = "Rechnungsempfänger" });

        model.Entity<Property>().HasIndex(p => new { p.DocumentId, p.PropertyFieldId }).IsUnique();
        model.Entity<Document>().Property(d => d.DocumentModifiedTime).IsConcurrencyToken();

        // Existing Date values use midnight UTC in a PostgreSQL timestamptz column.
        model.Entity<PropertyValue>().Property(propertyValue => propertyValue.DateValue)
            .HasConversion(new ValueConverter<DateOnly, DateTimeOffset>(
                calendarDate => new DateTimeOffset(calendarDate, TimeOnly.MinValue, TimeSpan.Zero),
                timestamp => DateOnly.FromDateTime(timestamp.UtcDateTime)));
    }

    private static PropertyField CreatePropertyField(int propertyFieldId,
        string propertyFieldName, PropertyType propertyType = PropertyType.Text)
    {
        return new()
        {
            PropertyFieldId = propertyFieldId,
            PropertyFieldName = propertyFieldName,
            PropertyType = propertyType
        };
    }

    private static DocumentTypePropertyField CreateAssignment(int documentTypeId, int propertyFieldId,
        int displayOrder, bool recommended = false)
    {
        return new()
        {
            DocumentTypeId = documentTypeId,
            PropertyFieldId = propertyFieldId,
            DisplayOrder = displayOrder,
            IsRecommended = recommended
        };
    }
}
