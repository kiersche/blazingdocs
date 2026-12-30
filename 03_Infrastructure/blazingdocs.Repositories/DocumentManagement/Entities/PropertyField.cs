using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using blazingdocs.Domain.Propertys;

namespace blazingdocs.core.Model;

public class PropertyField
{
    public int PropertyFieldId { get; set; }
    [Column("Name")]
    public string PropertyFieldName { get; set; } = null!;
    public PropertyType PropertyType { get; set; }

    public ICollection<DocumentType> DocumentTypes { get; set; } = [];
    public ICollection<DocumentTypePropertyField> DocumentTypePropertyFields { get; set; } = [];

    public PropertyFieldDefinition ToDomain()
    {
        return new(new(PropertyFieldId), new(PropertyFieldName), PropertyType);
    }

    public static PropertyField FromDomain(PropertyFieldDefinition propertyField)
    {
        return new()
        {
            PropertyFieldId = propertyField.PropertyFieldId.Value,
            PropertyFieldName = propertyField.PropertyFieldName.Value,
            PropertyType = propertyField.PropertyType
        };
    }
}
