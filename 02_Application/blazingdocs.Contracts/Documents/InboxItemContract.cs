using System;
using System.Text.Json.Serialization;
using blazingdocs.Domain.Documents;

namespace blazingdocs.Contracts.Documents;

public sealed class InboxItemContract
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

    public InboxItem ToDomain() => new(
        new(DocumentId),
        new(DocumentTypeId),
        new(OriginalFilename),
        DocumentTitle is null ? null : new(DocumentTitle),
        new(DocumentCreatedTime),
        new(DocumentModifiedTime),
        DocumentReviewedTime is null ? null : new(DocumentReviewedTime.Value));

    public static InboxItemContract FromDomain(InboxItem inboxItem) => new()
    {
        DocumentId = inboxItem.DocumentId.Value,
        DocumentTypeId = inboxItem.DocumentTypeId.Value,
        OriginalFilename = inboxItem.OriginalFilename.Value,
        DocumentTitle = inboxItem.DocumentTitle?.Value,
        DocumentCreatedTime = inboxItem.DocumentCreatedTime.Value,
        DocumentModifiedTime = inboxItem.DocumentModifiedTime.Value,
        DocumentReviewedTime = inboxItem.DocumentReviewedTime?.Value
    };
}
