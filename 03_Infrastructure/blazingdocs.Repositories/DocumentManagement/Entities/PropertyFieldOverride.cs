using System.ComponentModel.DataAnnotations.Schema;

namespace blazingdocs.core.Model;

public class PropertyFieldOverride
{
    public int DocumentTypeId { get; set; }
    public int PropertyFieldId { get; set; }
    [Column("Name")]
    public string? PropertyFieldName { get; set; }
    public bool? IsRecommended { get; set; }
    public int? DisplayOrder { get; set; }

    public Domain.Propertys.PropertyFieldOverride ToDomain()
    {
        return new(
        new(DocumentTypeId),
        new(PropertyFieldId),
        PropertyFieldName is { } propertyFieldName ? new(propertyFieldName) : null,
        IsRecommended is { } isRecommended ? new(isRecommended) : null,
        DisplayOrder is { } displayOrder ? new(displayOrder) : null);
    }

    public static PropertyFieldOverride FromDomain(Domain.Propertys.PropertyFieldOverride propertyFieldOverride)
    {
        return new()
        {
            DocumentTypeId = propertyFieldOverride.DocumentTypeId.Value,
            PropertyFieldId = propertyFieldOverride.PropertyFieldId.Value,
            PropertyFieldName = propertyFieldOverride.PropertyFieldName?.Value,
            IsRecommended = propertyFieldOverride.IsRecommended?.Value,
            DisplayOrder = propertyFieldOverride.DisplayOrder?.Value
        };
    }
}
