using System;
using System.Text.Json.Serialization;
using blazingdocs.Domain.Documents;

namespace blazingdocs.Contracts.Documents;

public sealed class DocumentReviewRequestContract
{
    [JsonPropertyName("modified")]
    public required DateTimeOffset DocumentModifiedTime { get; init; }

    public DocumentModifiedTime ToDomain()
    {
        return new(DocumentModifiedTime);
    }

    public static DocumentReviewRequestContract FromDomain(DocumentModifiedTime expectedModifiedTime)
    {
        return new()
        {
            DocumentModifiedTime = expectedModifiedTime.Value
        };
    }
}
