using System;
using System.Text.Json.Serialization;
using blazingdocs.Domain.Documents;

namespace blazingdocs.Contracts.Documents;

public sealed class DocumentListItemContract
{
    [JsonPropertyName("id")]
    public required int DocumentId { get; init; }

    [JsonPropertyName("typeId")]
    public required int DocumentTypeId { get; init; }

    [JsonPropertyName("filename")]
    public required string OriginalFilename { get; init; }

    [JsonPropertyName("title")]
    public string? DocumentTitle { get; init; }

    [JsonPropertyName("created")]
    public required DateTimeOffset DocumentCreatedTime { get; init; }

    [JsonPropertyName("modified")]
    public required DateTimeOffset DocumentModifiedTime { get; init; }

    [JsonPropertyName("reviewedAt")]
    public DateTimeOffset? DocumentReviewedTime { get; init; }

    public DocumentListItem ToDomain()
    {
        return new(
        new(DocumentId),
        new(DocumentTypeId),
        new(OriginalFilename),
        DocumentTitle is null ? null : new(DocumentTitle),
        new(DocumentCreatedTime),
        new(DocumentModifiedTime),
        DocumentReviewedTime is null ? null : new(DocumentReviewedTime.Value));
    }

    public static DocumentListItemContract FromDomain(DocumentListItem documentListItem)
    {
        return new()
        {
            DocumentId = documentListItem.DocumentId.Value,
            DocumentTypeId = documentListItem.DocumentTypeId.Value,
            OriginalFilename = documentListItem.OriginalFilename.Value,
            DocumentTitle = documentListItem.DocumentTitle?.Value,
            DocumentCreatedTime = documentListItem.DocumentCreatedTime.Value,
            DocumentModifiedTime = documentListItem.DocumentModifiedTime.Value,
            DocumentReviewedTime = documentListItem.DocumentReviewedTime?.Value
        };
    }
}
