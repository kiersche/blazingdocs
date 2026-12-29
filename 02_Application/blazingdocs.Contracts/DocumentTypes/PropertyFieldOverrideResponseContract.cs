using blazingdocs.Domain;
using blazingdocs.Domain.Documents;
using blazingdocs.Domain.Propertys;

namespace blazingdocs.Contracts.DocumentTypes;

public sealed class PropertyFieldOverrideResponseContract
{
    public required int Id { get; init; }
    public string? Name { get; init; }
    public bool? IsRecommended { get; init; }
    public int? DisplayOrder { get; init; }

    public PropertyFieldOverride ToDomain(int documentTypeId)
    {
        if (Name is null && IsRecommended is null && DisplayOrder is null)
        {
            throw new DocumentValidationException("Mindestens eine Einstellung ist erforderlich.");
        }

        return new(new(documentTypeId), new(Id),
            Name is null ? null : new(CatalogRules.ValidateName(Name)),
            IsRecommended is null ? null : new(IsRecommended.Value),
            DisplayOrder is null ? null : new(DisplayOrder.Value));
    }

    public static PropertyFieldOverrideResponseContract FromDomain(PropertyFieldOverride field)
    {
        return new()
        {
            Id = field.PropertyFieldId.Value,
            Name = field.PropertyFieldName?.Value,
            IsRecommended = field.IsRecommended?.Value,
            DisplayOrder = field.DisplayOrder?.Value
        };
    }
}
