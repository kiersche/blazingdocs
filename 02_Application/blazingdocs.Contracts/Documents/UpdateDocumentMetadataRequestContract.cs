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

    public int[]? CategoryIds { get; init; }
    public PaperLocationContract? Paper { get; init; }

    public DocumentMetadataUpdate ToDomain()
    {
        return new(
        new(DocumentTypeId),
        PropertyFieldValues.Select(pair => new PropertyInput(new(pair.Key), new(pair.Value))).ToArray(),
        new(DocumentModifiedTime),
        CategoryIds?.Select(categoryId => new Domain.CategoryId(categoryId)).ToArray(),
        Paper?.ToDomain());
    }

    public static UpdateDocumentMetadataRequestContract FromDomain(DocumentMetadataUpdate update)
    {
        return new()
        {
            CategoryIds = update.CategoryIds?.Select(categoryId => categoryId.Value).ToArray(),
            Paper = update.Paper is null ? null : PaperLocationContract.FromDomain(update.Paper),
            DocumentTypeId = update.DocumentTypeId.Value,
            PropertyFieldValues = update.PropertyInputs.ToDictionary(input => input.PropertyFieldId.Value, input => input.PropertyFieldInput.Value),
            DocumentModifiedTime = update.ExpectedDocumentModifiedTime.Value
        };
    }
}
