using blazingdocs.Domain.DocumentTypes;

namespace blazingdocs.Domain.Documents;

public record InboxItem(
    DocumentId DocumentId,
    DocumentTypeId DocumentTypeId,
    OriginalFilename OriginalFilename,
    DocumentTitle? DocumentTitle,
    DocumentCreatedTime DocumentCreatedTime,
    DocumentModifiedTime DocumentModifiedTime,
    DocumentReviewedTime? DocumentReviewedTime);
