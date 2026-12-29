using System.Threading;
using System.Threading.Tasks;
using blazingdocs.Domain.Documents;

namespace blazingdocs.Domain;

public interface IDocumentRepository
{
    Task<DocumentListItem[]> GetDocumentsAsync(CancellationToken cancellationToken);
    Task<DocumentListItem[]> QueryDocumentsAsync(DocumentQuery query, CancellationToken cancellationToken);
    Task<Document?> GetDocumentAsync(DocumentId documentId, CancellationToken cancellationToken);
    Task<Document> UpdateDocumentAsync(Document updatedDocument,
        DocumentModifiedTime expectedModifiedTime, DocumentMetadataUpdate? metadata, CancellationToken cancellationToken);
    Task<DocumentId> CreateDocumentAsync(OriginalFilename originalFilename, RelativePath relativePath, CancellationToken cancellationToken);
    Task<StoredFile?> GetDocumentFileAsync(DocumentId documentId, CancellationToken cancellationToken);
}
