using System;
using blazingdocs.Domain.Propertys;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace blazingdocs.core.Model;

internal static class DocumentSchema
{
    public const int Root = 1, Correspondence = 2, Invoice = 3;
    public const int Title = 1, DocumentDate = 2, Notes = 3;
    private const int Sender = 4, Recipient = 5;
    private const int FirstCustomId = 100;

    public static void ConfigureDocumentSchema(ModelBuilder model)
    {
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
        propertyFields.HasOne<DocumentType>().WithMany(t => t.PropertyFields)
            .HasForeignKey(f => f.DocumentTypeId).OnDelete(DeleteBehavior.Restrict);
        propertyFields.HasData(
            CreatePropertyField(Title, Root, "Titel", 10),
            CreatePropertyField(DocumentDate, Root, "Dokumentdatum", 20, PropertyType.Date),
            CreatePropertyField(Notes, Root, "Notizen", 1000),
            CreatePropertyField(Sender, Correspondence, "Absender", 30),
            CreatePropertyField(Recipient, Correspondence, "Empfänger", 40),
            CreatePropertyField(6, Invoice, "Rechnungsnummer", 50, recommended: true),
            CreatePropertyField(7, Invoice, "Rechnungsbetrag", 60, PropertyType.Money, true),
            CreatePropertyField(8, Invoice, "Fälligkeitsdatum", 70, PropertyType.Date),
            CreatePropertyField(9, 4, "Vertragsnummer", 30),
            CreatePropertyField(10, 4, "Vertragsbeginn", 40, PropertyType.Date),
            CreatePropertyField(11, 4, "Vertragsende", 50, PropertyType.Date),
            CreatePropertyField(12, 5, "Aussteller", 30));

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

    private static PropertyField CreatePropertyField(int propertyFieldId, int documentTypeId,
        string propertyFieldName, int displayOrder, PropertyType propertyType = PropertyType.Text, bool recommended = false)
    {
        return new()
        {
            PropertyFieldId = propertyFieldId,
            DocumentTypeId = documentTypeId,
            PropertyFieldName = propertyFieldName,
            DisplayOrder = displayOrder,
            PropertyType = propertyType,
            IsRecommended = recommended
        };
    }
}
