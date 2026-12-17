using System.ComponentModel.DataAnnotations.Schema;
using blazingdocs.Domain.Propertys;

namespace blazingdocs.core.Model;

public class PropertyField
{
    public int PropertyFieldId { get; set; }
    public int DocumentTypeId { get; set; }
    public bool IsRecommended { get; set; }
    public int DisplayOrder { get; set; }
    [Column("Name")]
    public string PropertyFieldName { get; set; } = null!;
    public PropertyType PropertyType { get; set; }

    public Domain.Propertys.PropertyField ToDomain()
    {
        return new(
        new(PropertyFieldId),
        new(PropertyFieldName),
        PropertyType,
        new(IsRecommended),
        new(DisplayOrder));
    }

    public static PropertyField FromDomain(Domain.Propertys.PropertyField propertyField,
        Domain.DocumentTypes.DocumentTypeId documentTypeId)
    {
        return new()
        {
            DocumentTypeId = documentTypeId.Value,
            PropertyFieldId = propertyField.PropertyFieldId.Value,
            PropertyFieldName = propertyField.PropertyFieldName.Value,
            PropertyType = propertyField.PropertyType,
            IsRecommended = propertyField.IsRecommended.Value,
            DisplayOrder = propertyField.DisplayOrder.Value
        };
    }
}
