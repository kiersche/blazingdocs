using System.Threading;
using System.Threading.Tasks;
using blazingdocs.Domain.Documents;
using blazingdocs.Domain.DocumentTypes;

namespace blazingdocs.ApplicationServices.Documents;

public interface IInboxApplicationService
{
    Task<InboxItem[]> GetInboxItemsAsync(CancellationToken cancellationToken);
    Task<DocumentTypeDefinition[]> GetDocumentTypesAsync(CancellationToken cancellationToken);
    Task<Document?> GetDocumentAsync(DocumentId documentId, CancellationToken cancellationToken);
    Task<Document?> UpdateDocumentMetadataAsync(DocumentId documentId,
        DocumentMetadataUpdate update, CancellationToken cancellationToken);
    Task<DocumentId> ImportDocumentAsync(DocumentFile documentFile, CancellationToken cancellationToken);
    Task<DocumentFile?> OpenDocumentFileAsync(DocumentId documentId, CancellationToken cancellationToken);
}
