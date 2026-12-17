using System;
using blazingdocs.Domain.Documents;

namespace blazingdocs.Repositories;

internal static class DocumentListItemAssembler
{
    public static DocumentListItem ToDomain(int documentId, int documentTypeId, string originalFilename,
        string? documentTitle, DateTimeOffset documentCreatedTime, DateTimeOffset documentModifiedTime,
        DateTimeOffset? documentReviewedTime)
    {
        return new(
            new(documentId), new(documentTypeId), new(originalFilename),
            documentTitle is null ? null : new(documentTitle),
            new(documentCreatedTime), new(documentModifiedTime),
            documentReviewedTime is { } reviewedTime ? new(reviewedTime) : null);
    }
}
