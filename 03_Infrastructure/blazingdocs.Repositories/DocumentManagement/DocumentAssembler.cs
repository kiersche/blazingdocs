using System.Collections.Generic;
using System.Linq;
using blazingdocs.core.Model;
using blazingdocs.Domain.DocumentTypes;

namespace blazingdocs.Repositories;

internal static class DocumentAssembler
{
    public static Domain.Documents.Document ToDomain(Document document, DocumentTypeDefinition documentType)
    {
        return new(
            new(document.DocumentId), new(document.DocumentCreatedTime), new(document.DocumentModifiedTime),
            document.PhysicalDocument?.ToDomain(), documentType,
            ToDomainProperties(document.Properties, documentType),
            document.Files.Select(file => file.ToDomain()).ToArray(),
            document.Categories.Select(category => category.ToDomain()).ToArray(),
            document.DocumentReviewedTime is { } reviewedTime ? new(reviewedTime) : null);
    }

    internal static Domain.Propertys.Property[] ToDomainProperties(
        IEnumerable<Property> properties, DocumentTypeDefinition documentType)
    {
        Dictionary<int, Domain.Propertys.PropertyField> propertyFields = documentType.PropertyFields.ToDictionary(field => field.PropertyFieldId.Value);
        return properties.Select(property =>
            PropertyAssembler.ToDomain(property, propertyFields[property.PropertyFieldId])).ToArray();
    }

    public static Document FromDomain(Domain.Documents.Document document)
    {
        return new()
        {
            DocumentId = document.DocumentId.Value,
            DocumentTypeId = document.DocumentType.DocumentTypeId.Value,
            DocumentCreatedTime = document.DocumentCreatedTime.Value,
            DocumentModifiedTime = document.DocumentModifiedTime.Value,
            DocumentReviewedTime = document.DocumentReviewedTime?.Value,
            PhysicalDocument = document.PhysicalDocument is null ? null :
            PhysicalDocument.FromDomain(document.PhysicalDocument, document.DocumentId),
            Properties = document.Properties.Select(property =>
                PropertyAssembler.FromDomain(property, document.DocumentId)).ToList(),
            Files = document.Files.Select(file => File.FromDomain(file, document.DocumentId)).ToList(),
            Categories = document.Categories.Select(Category.FromDomain).ToList()
        };
    }

    internal static Document CreateDocument(Domain.StoredFileFactory importedFile, Domain.Documents.DocumentCreatedTime createdTime)
    {
        return new()
        {
            DocumentTypeId = DocumentSchema.Root,
            DocumentCreatedTime = createdTime.Value,
            DocumentModifiedTime = createdTime.Value,
            Files = [File.FromDomain(importedFile)]
        };
    }

    // Preserve tracked identities and leave file, category and paper relationships untouched.
    internal static void ApplyDocumentMetadata(Document document, Domain.Documents.Document updatedDocument)
    {
        document.DocumentTypeId = updatedDocument.DocumentType.DocumentTypeId.Value;
        document.DocumentModifiedTime = updatedDocument.DocumentModifiedTime.Value;
        document.DocumentReviewedTime = updatedDocument.DocumentReviewedTime?.Value;
        foreach (Domain.Propertys.Property property in updatedDocument.Properties)
        {
            Property? existingProperty = document.Properties.SingleOrDefault(item =>
                item.PropertyFieldId == property.PropertyField.PropertyFieldId.Value);
            if (existingProperty is null)
            {
                document.Properties.Add(PropertyAssembler.FromDomain(property, updatedDocument.DocumentId));
            }
            else if (existingProperty.PropertyValue is null)
            {
                existingProperty.PropertyValue = PropertyValue.FromDomain(property.PropertyValue!);
            }
            else
            {
                existingProperty.PropertyValue.ApplyPropertyValue(property.PropertyValue!);
            }
        }
    }
}
