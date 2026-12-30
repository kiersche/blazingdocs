using System;
using System.Text.Json.Serialization;
using blazingdocs.Domain.Propertys;

namespace blazingdocs.Contracts.DocumentTypes;

public sealed class PropertyFieldDefinitionResponseContract
{
    [JsonPropertyName("id")]
    public required int PropertyFieldId { get; init; }

    [JsonPropertyName("name")]
    public required string PropertyFieldName { get; init; }

    [JsonPropertyName("type")]
    public required string PropertyType { get; init; }

    public PropertyFieldDefinition ToDomain()
    {
        return new(
            new(PropertyFieldId), new(PropertyFieldName),
            Enum.Parse<Domain.Propertys.PropertyType>(PropertyType));
    }

    public static PropertyFieldDefinitionResponseContract FromDomain(PropertyFieldDefinition propertyField)
    {
        return new()
        {
            PropertyFieldId = propertyField.PropertyFieldId.Value,
            PropertyFieldName = propertyField.PropertyFieldName.Value,
            PropertyType = propertyField.PropertyType.ToString()
        };
    }
}
