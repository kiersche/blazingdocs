using System.Threading;
using System.Threading.Tasks;
using blazingdocs.Domain.Documents;

namespace blazingdocs.ApplicationServices.Documents;

public interface IDocumentApplicationService
{
    Task<DocumentListItem[]> GetDocumentsAsync(CancellationToken cancellationToken);
    Task<DocumentListItem[]> QueryDocumentsAsync(DocumentQuery query, CancellationToken cancellationToken);
    Task<Document?> GetDocumentAsync(DocumentId documentId, CancellationToken cancellationToken);
    Task<Document?> UpdateDocumentMetadataAsync(DocumentId documentId,
        DocumentMetadataUpdate update, CancellationToken cancellationToken);
    Task<Document?> UpdateDocumentMetadataAndReviewAsync(DocumentId documentId,
        DocumentMetadataUpdate update, CancellationToken cancellationToken);
    Task<Document?> ReviewDocumentAsync(DocumentId documentId,
        DocumentModifiedTime expectedModifiedTime, CancellationToken cancellationToken);
    Task<Document?> RevokeDocumentReviewAsync(DocumentId documentId,
        DocumentModifiedTime expectedModifiedTime, CancellationToken cancellationToken);
    Task<DocumentFile?> OpenDocumentFileAsync(DocumentId documentId, CancellationToken cancellationToken);
}
