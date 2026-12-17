using System.Collections.Generic;
using System.Linq;
using blazingdocs.Domain.DocumentTypes;
using blazingdocs.Domain.PhysicalDocuments;
using blazingdocs.Domain.Propertys;

namespace blazingdocs.Domain.Documents;

public record Document(
    DocumentId DocumentId,
    DocumentCreatedTime DocumentCreatedTime,
    DocumentModifiedTime DocumentModifiedTime,
    PhysicalDocument? PhysicalDocument,
    DocumentTypeDefinition DocumentType,
    IReadOnlyList<Property> Properties,
    IReadOnlyList<StoredFile> Files,
    IReadOnlyList<Category> Categories,
    DocumentReviewedTime? DocumentReviewedTime = null)
{
    public IsDocumentReviewed IsDocumentReviewed => new(DocumentReviewedTime is not null);

    public Document UpdateDocumentMetadata(DocumentMetadataUpdate update,
        IReadOnlyList<DocumentTypeDefinition> documentTypes, DocumentModifiedTime modifiedTime)
    {
        if (DocumentModifiedTime != update.ExpectedDocumentModifiedTime)
            throw new DocumentConflictException(DocumentId);

        var targetType = documentTypes.SingleOrDefault(type => type.DocumentTypeId == update.DocumentTypeId)
            ?? throw new DocumentValidationException("Unbekannte Dokumentart.");
        var targetFields = targetType.PropertyFields.ToDictionary(field => field.PropertyFieldId);
        if (Properties.Any(property => !targetFields.ContainsKey(property.PropertyField.PropertyFieldId)))
            throw new DocumentValidationException("Bitte zuerst die Angaben entfernen, die bei der neuen Dokumentart entfallen.");

        var existingProperties = Properties.ToDictionary(property => property.PropertyField.PropertyFieldId);
        var updatedProperties = new List<Property>();
        foreach (var (propertyFieldId, fieldInput) in update.PropertyInputs)
        {
            if (!targetFields.Remove(propertyFieldId, out var propertyField))
                throw new DocumentValidationException("Ein Feld ist doppelt oder gehört nicht zur gewählten Dokumentart.");
            if (string.IsNullOrWhiteSpace(fieldInput.Value)) continue;

            var existingProperty = existingProperties.GetValueOrDefault(propertyFieldId);
            var propertyValue = PropertyValue.ParsePropertyValue(propertyField, fieldInput,
                existingProperty?.PropertyValue?.PropertyValueId);
            updatedProperties.Add(new(existingProperty?.PropertyId, propertyField, propertyValue));
        }

        return this with
        {
            DocumentType = targetType,
            Properties = updatedProperties,
            DocumentModifiedTime = modifiedTime
        };
    }

    public Document ReviewDocument(DocumentModifiedTime modifiedTime) => this with
    {
        DocumentModifiedTime = modifiedTime,
        DocumentReviewedTime = DocumentReviewedTime ?? new DocumentReviewedTime(modifiedTime.Value)
    };

    public Document RevokeDocumentReview(DocumentModifiedTime modifiedTime) => this with
    {
        DocumentModifiedTime = modifiedTime,
        DocumentReviewedTime = null
    };
}
