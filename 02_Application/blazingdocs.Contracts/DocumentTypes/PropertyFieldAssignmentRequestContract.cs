using blazingdocs.Domain;
using blazingdocs.Domain.Propertys;

namespace blazingdocs.Contracts.DocumentTypes;

public sealed class PropertyFieldAssignmentRequestContract
{
    public int? PropertyFieldId { get; init; }
    public string? DisplayName { get; init; }
    public required bool IsRecommended { get; init; }
    public required int DisplayOrder { get; init; }

    public PropertyFieldAssignment ToDomain(int? propertyFieldId = null)
    {
        if ((propertyFieldId ?? PropertyFieldId) is not int id ||
            (PropertyFieldId.HasValue && PropertyFieldId != id))
        {
            throw new Domain.Documents.DocumentValidationException("Bitte eine eindeutige Feld-ID angeben.");
        }

        return new(new(id), DisplayName is null ? null : new(CatalogRules.ValidateName(DisplayName)),
            new(IsRecommended), new(DisplayOrder));
    }

    public static PropertyFieldAssignmentRequestContract FromDomain(PropertyFieldAssignment assignment)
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
