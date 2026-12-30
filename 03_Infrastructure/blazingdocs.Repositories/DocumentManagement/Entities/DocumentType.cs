using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace blazingdocs.core.Model;

public class DocumentType
{
    public int DocumentTypeId { get; set; }
    [Column("Name")]
    public string DocumentTypeName { get; set; } = null!;

    public ICollection<PropertyField> PropertyFields { get; set; } = [];
    public ICollection<DocumentTypePropertyField> DocumentTypePropertyFields { get; set; } = [];

    [Column("ParentId")]
    public int? ParentDocumentTypeId { get; set; }
    public DocumentType? Parent { get; set; }
    public ICollection<DocumentType> Children { get; set; } = [];

    public ICollection<Document> Documents { get; set; } = [];

    public Domain.DocumentTypes.DocumentType ToDomain()
    {
        return new(
            new(DocumentTypeId),
            new(DocumentTypeName),
            ParentDocumentTypeId is { } parentDocumentTypeId ? new(parentDocumentTypeId) : null,
            DocumentTypePropertyFields.Select(assignment => Domain.DocumentTypes.DocumentTypeAssembler.ResolveDirectField(
                new(DocumentTypeId), assignment.PropertyField.ToDomain(), assignment.ToDomain())).ToArray());
    }

    public static DocumentType FromDomain(Domain.DocumentTypes.DocumentType documentType)
    {
        return new()
        {
            DocumentTypeId = documentType.DocumentTypeId.Value,
            DocumentTypeName = documentType.DocumentTypeName.Value,
            ParentDocumentTypeId = documentType.ParentDocumentTypeId?.Value
        };
    }
}
