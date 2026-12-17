using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using blazingdocs.Domain.Documents;
using blazingdocs.Domain.Propertys;

namespace blazingdocs.Contracts.Documents;

public sealed class DocumentResponseContract
{
    [JsonPropertyName("typeId")]
    public required int DocumentTypeId { get; init; }

    [JsonPropertyName("values")]
    public required Dictionary<int, string> PropertyFieldValues { get; init; }

    [JsonPropertyName("modified")]
    public required DateTimeOffset DocumentModifiedTime { get; init; }

    [JsonPropertyName("reviewed")]
    public required bool IsDocumentReviewed { get; init; }

    public DocumentMetadataUpdate ToDomain()
    {
        return new(
        new(DocumentTypeId),
        PropertyFieldValues.Select(pair => new PropertyInput(new(pair.Key), new(pair.Value))).ToArray(),
        new(DocumentModifiedTime));
    }

    public static DocumentResponseContract FromDomain(Document document)
    {
        return new()
        {
            DocumentTypeId = document.DocumentType.DocumentTypeId.Value,
            PropertyFieldValues = document.Properties.ToDictionary(
            property => property.PropertyField.PropertyFieldId.Value,
            property => property.PropertyValue?.ToFieldInput().Value ?? ""),
            DocumentModifiedTime = document.DocumentModifiedTime.Value,
            IsDocumentReviewed = document.IsDocumentReviewed.Value
        };
    }
}
