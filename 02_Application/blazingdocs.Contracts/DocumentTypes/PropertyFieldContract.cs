using System;
using System.Text.Json.Serialization;
using blazingdocs.Domain.Propertys;

namespace blazingdocs.Contracts.DocumentTypes;

public sealed class PropertyFieldContract
{
    [JsonPropertyName("id")]
    public required int PropertyFieldId { get; init; }

    [JsonPropertyName("name")]
    public required string PropertyFieldName { get; init; }

    [JsonPropertyName("type")]
    public required string PropertyType { get; init; }

    public required bool IsRecommended { get; init; }

    public required int DisplayOrder { get; init; }

    public PropertyField ToDomain()
    {
        return new(
        new(PropertyFieldId),
        new(PropertyFieldName),
        Enum.Parse<Domain.Propertys.PropertyType>(PropertyType),
        new(IsRecommended),
        new(DisplayOrder));
    }

    public static PropertyFieldContract FromDomain(PropertyField propertyField)
    {
        return new()
        {
            PropertyFieldId = propertyField.PropertyFieldId.Value,
            PropertyFieldName = propertyField.PropertyFieldName.Value,
            PropertyType = propertyField.PropertyType.ToString(),
            IsRecommended = propertyField.IsRecommended.Value,
            DisplayOrder = propertyField.DisplayOrder.Value
        };
    }
}
