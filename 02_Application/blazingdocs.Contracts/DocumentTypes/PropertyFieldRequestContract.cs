using System;
using blazingdocs.Domain;
using blazingdocs.Domain.Documents;
using blazingdocs.Domain.Propertys;

namespace blazingdocs.Contracts.DocumentTypes;

public sealed class PropertyFieldRequestContract
{
    public required string Name { get; init; }
    public required string Type { get; init; }

    public PropertyFieldDefinition ToDomain(int propertyFieldId = 0)
    {
        if (!Enum.TryParse(Type, out PropertyType propertyType) || propertyType.ToString() != Type || !Enum.IsDefined(propertyType))
        {
            throw new DocumentValidationException("Unbekannter Feldtyp.");
        }

        return new(new(propertyFieldId), new(CatalogRules.ValidateName(Name)), propertyType);
    }

    public static PropertyFieldRequestContract FromDomain(PropertyFieldDefinition field)
    {
        return new()
        {
            Type = field.PropertyType.ToString(),
            Name = field.PropertyFieldName.Value
        };
    }
}
