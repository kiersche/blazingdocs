using blazingdocs.Domain;
using blazingdocs.Domain.Propertys;

namespace blazingdocs.Contracts.DocumentTypes;

public sealed class PropertyFieldAssignmentResponseContract
{
    public required int PropertyFieldId { get; init; }
    public string? DisplayName { get; init; }
    public required bool IsRecommended { get; init; }
    public required int DisplayOrder { get; init; }

    public PropertyFieldAssignment ToDomain()
    {
        return new(new(PropertyFieldId), DisplayName is null ? null : new(CatalogRules.ValidateName(DisplayName)),
            new(IsRecommended), new(DisplayOrder));
    }

    public static PropertyFieldAssignmentResponseContract FromDomain(PropertyFieldAssignment assignment)
    {
        return new()
        {
            PropertyFieldId = assignment.PropertyFieldId.Value,
            DisplayName = assignment.DisplayName?.Value,
            IsRecommended = assignment.IsRecommended.Value,
            DisplayOrder = assignment.DisplayOrder.Value
        };
    }
}
