using System;
using blazingdocs.Domain;
using blazingdocs.Domain.Documents;
using blazingdocs.Domain.Propertys;

namespace blazingdocs.Contracts.DocumentTypes;

public sealed class PropertyFieldRequestContract
{
    public required string Name { get; init; }
    public required string Type { get; init; }
    public required bool IsRecommended { get; init; }
    public required int DisplayOrder { get; init; }

    public PropertyField ToDomain(int propertyFieldId = 0)
    {
        if (!Enum.TryParse(Type, out PropertyType propertyType) || propertyType.ToString() != Type || !Enum.IsDefined(propertyType))
        {
            throw new DocumentValidationException("Unbekannter Feldtyp.");
        }

        return new(new(propertyFieldId), new(CatalogRules.ValidateName(Name)), propertyType, new(IsRecommended), new(DisplayOrder));
    }

    public static PropertyFieldRequestContract FromDomain(PropertyField field)
    {
        return new()
        {
            Type = field.PropertyType.ToString(),
            Name = field.PropertyFieldName.Value,
            IsRecommended = field.IsRecommended.Value,
            DisplayOrder = field.DisplayOrder.Value
        };
    }
}
