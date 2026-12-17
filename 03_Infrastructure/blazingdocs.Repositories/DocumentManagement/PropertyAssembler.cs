using blazingdocs.core.Model;
using blazingdocs.Domain.Documents;

namespace blazingdocs.Repositories;

internal static class PropertyAssembler
{
    public static Domain.Propertys.Property ToDomain(Property property, Domain.Propertys.PropertyField effectiveField)
    {
        return new(new(property.PropertyId), effectiveField, property.PropertyValue?.ToDomain());
    }

    public static Property FromDomain(Domain.Propertys.Property property, DocumentId documentId)
    {
        return new()
        {
            DocumentId = documentId.Value,
            PropertyId = property.PropertyId?.Value ?? 0,
            PropertyFieldId = property.PropertyField.PropertyFieldId.Value,
            PropertyValueId = property.PropertyValue?.PropertyValueId?.Value,
            PropertyValue = property.PropertyValue is null ? null : PropertyValue.FromDomain(property.PropertyValue)
        };
    }
}
