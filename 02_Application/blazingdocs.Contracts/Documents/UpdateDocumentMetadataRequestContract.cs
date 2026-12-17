using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using blazingdocs.Domain.Documents;
using blazingdocs.Domain.Propertys;

namespace blazingdocs.Contracts.Documents;

public sealed class UpdateDocumentMetadataRequestContract
{
    [JsonPropertyName("typeId")]
    public required int DocumentTypeId { get; init; }

    [JsonPropertyName("values")]
    public required Dictionary<int, string> PropertyFieldValues { get; init; }

    [JsonPropertyName("modified")]
    public required DateTimeOffset DocumentModifiedTime { get; init; }

    [JsonPropertyName("reviewed")]
    public required bool IsDocumentReviewed { get; init; }

    public DocumentMetadataUpdate ToDomain() => new(
        new(DocumentTypeId),
        PropertyFieldValues.Select(pair => new PropertyInput(new(pair.Key), new(pair.Value))).ToArray(),
        new(DocumentModifiedTime),
        new(IsDocumentReviewed));

    public static UpdateDocumentMetadataRequestContract FromDomain(DocumentMetadataUpdate update) => new()
    {
        DocumentTypeId = update.DocumentTypeId.Value,
        PropertyFieldValues = update.PropertyInputs.ToDictionary(input => input.PropertyFieldId.Value, input => input.PropertyFieldInput.Value),
        DocumentModifiedTime = update.ExpectedDocumentModifiedTime.Value,
        IsDocumentReviewed = update.IsDocumentReviewed.Value
    };
}
