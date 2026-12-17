using System.Threading;
using System.Threading.Tasks;
using blazingdocs.Domain.Documents;
using blazingdocs.Domain.DocumentTypes;

namespace blazingdocs.Domain;

public interface IDocumentRepository
{
    Task<InboxItem[]> GetInboxItemsAsync(CancellationToken cancellationToken);
    Task<DocumentTypeDefinition[]> GetDocumentTypesAsync(CancellationToken cancellationToken);
    Task<Document?> GetDocumentAsync(DocumentId documentId, CancellationToken cancellationToken);
    Task<Document> UpdateDocumentMetadataAsync(Document updatedDocument,
        DocumentModifiedTime expectedModifiedTime, CancellationToken cancellationToken);
    Task<DocumentId> CreateDocumentAsync(OriginalFilename originalFilename, RelativePath relativePath, CancellationToken cancellationToken);
    Task<StoredFile?> GetDocumentFileAsync(DocumentId documentId, CancellationToken cancellationToken);
    Task<StoredFile> SaveFileAsync(StoredFileFactory storedFileFactory, CancellationToken cancellationToken);
}
