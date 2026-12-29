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

    public static DocumentResponseContract FromDomain(Document document)
    {
        return new()
        {
            CategoryIds = document.Categories.Select(category => category.CategoryId.Value).Order().ToArray(),
            Paper = document.PhysicalDocument is { } paper
                ? PaperLocationContract.FromDomain(new(paper.PhysicalDocumentContainer.PhysicalDocumentContainerId, paper.IndexInContainer))
                : null,
            DocumentTypeId = document.DocumentType.DocumentTypeId.Value,
            PropertyFieldValues = document.Properties.ToDictionary(
            property => property.PropertyField.PropertyFieldId.Value,
            property => property.PropertyValue?.ToFieldInput().Value ?? ""),
            DocumentModifiedTime = document.DocumentModifiedTime.Value,
            IsDocumentReviewed = document.IsDocumentReviewed.Value
        };
    }
}
