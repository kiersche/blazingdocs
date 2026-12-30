using System;
using System.Text.Json.Serialization;
using blazingdocs.Domain.Propertys;

namespace blazingdocs.Contracts.DocumentTypes;

public sealed class PropertyFieldResponseContract
{
    [JsonPropertyName("id")]
    public required int PropertyFieldId { get; init; }

    [JsonPropertyName("name")]
    public required string PropertyFieldName { get; init; }

    [JsonPropertyName("type")]
    public required string PropertyType { get; init; }

    public required bool IsRecommended { get; init; }

    public required int DisplayOrder { get; init; }

    public required int SourceDocumentTypeId { get; init; }
    public required bool IsInherited { get; init; }
    public required bool HasOverride { get; init; }

    public PropertyField ToDomain()
    {
        return new(
            new(PropertyFieldId), new(PropertyFieldName),
            Enum.Parse<Domain.Propertys.PropertyType>(PropertyType),
            new(IsRecommended), new(DisplayOrder), new(SourceDocumentTypeId), IsInherited, HasOverride);
    }

    public static PropertyFieldResponseContract FromDomain(PropertyField propertyField)
    {
        return new()
        {
            PropertyFieldId = propertyField.PropertyFieldId.Value,
            PropertyFieldName = propertyField.PropertyFieldName.Value,
            PropertyType = propertyField.PropertyType.ToString(),
            IsRecommended = propertyField.IsRecommended.Value,
            DisplayOrder = propertyField.DisplayOrder.Value,
            SourceDocumentTypeId = propertyField.SourceDocumentTypeId.Value,
            IsInherited = propertyField.IsInherited,
            HasOverride = propertyField.HasOverride
        };
    }
}
