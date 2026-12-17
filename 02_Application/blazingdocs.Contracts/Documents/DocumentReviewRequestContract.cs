using System;
using System.Text.Json.Serialization;
using blazingdocs.Domain.Documents;

namespace blazingdocs.Contracts.Documents;

public sealed class DocumentReviewRequestContract
{
    [JsonPropertyName("modified")]
    public required DateTimeOffset DocumentModifiedTime { get; init; }

    public DocumentModifiedTime ToDomain() => new(DocumentModifiedTime);

    public static DocumentReviewRequestContract FromDomain(DocumentModifiedTime expectedModifiedTime) => new()
    {
        DocumentModifiedTime = expectedModifiedTime.Value
    };
}
