using blazingdocs.Domain.Propertys;

namespace blazingdocs.core.Model;

public class DocumentTypePropertyField
{
    public int DocumentTypeId { get; set; }
    public DocumentType DocumentType { get; set; } = null!;
    public int PropertyFieldId { get; set; }
    public PropertyField PropertyField { get; set; } = null!;
    public string? DisplayName { get; set; }
    public bool IsRecommended { get; set; }
    public int DisplayOrder { get; set; }

    public PropertyFieldAssignment ToDomain()
    {
        return new(new(PropertyFieldId), DisplayName is null ? null : new(DisplayName),
            new(IsRecommended), new(DisplayOrder));
    }

    public static DocumentTypePropertyField FromDomain(Domain.DocumentTypes.DocumentTypeId documentTypeId,
        PropertyFieldAssignment assignment)
    {
        return new()
        {
            DocumentTypeId = documentTypeId.Value,
            PropertyFieldId = assignment.PropertyFieldId.Value,
            DisplayName = assignment.DisplayName?.Value,
            IsRecommended = assignment.IsRecommended.Value,
            DisplayOrder = assignment.DisplayOrder.Value
        };
    }
}
