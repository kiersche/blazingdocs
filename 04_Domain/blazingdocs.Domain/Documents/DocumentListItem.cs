using blazingdocs.Domain.DocumentTypes;

namespace blazingdocs.Domain.Documents;

public record DocumentListItem(
    DocumentId DocumentId,
    DocumentTypeId DocumentTypeId,
    OriginalFilename OriginalFilename,
    DocumentTitle? DocumentTitle,
    DocumentCreatedTime DocumentCreatedTime,
    DocumentModifiedTime DocumentModifiedTime,
    DocumentReviewedTime? DocumentReviewedTime);
