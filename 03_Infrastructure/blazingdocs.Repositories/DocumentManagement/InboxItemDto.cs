using System;
using blazingdocs.Domain.Documents;

namespace blazingdocs.Repositories;

internal sealed record InboxItemDto(int DocumentId, int DocumentTypeId, string OriginalFilename,
    string? DocumentTitle, DateTimeOffset DocumentCreatedTime, DateTimeOffset DocumentModifiedTime,
    DateTimeOffset? DocumentReviewedTime)
{
    public InboxItem ToDomain() => new(
        new(DocumentId), new(DocumentTypeId), new(OriginalFilename),
        DocumentTitle is null ? null : new(DocumentTitle),
        new(DocumentCreatedTime), new(DocumentModifiedTime),
        DocumentReviewedTime is { } reviewedTime ? new(reviewedTime) : null);

    public static InboxItemDto FromDomain(InboxItem inboxItem) => new(
        inboxItem.DocumentId.Value, inboxItem.DocumentTypeId.Value, inboxItem.OriginalFilename.Value,
        inboxItem.DocumentTitle?.Value, inboxItem.DocumentCreatedTime.Value, inboxItem.DocumentModifiedTime.Value,
        inboxItem.DocumentReviewedTime?.Value);
}
