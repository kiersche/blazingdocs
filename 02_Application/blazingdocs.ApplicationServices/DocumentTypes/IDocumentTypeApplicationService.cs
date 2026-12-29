using System.Threading;
using System.Threading.Tasks;
using blazingdocs.Domain;
using blazingdocs.Domain.DocumentTypes;

namespace blazingdocs.ApplicationServices.DocumentTypes;

public interface IDocumentTypeApplicationService
{
    Task<DocumentTypeDefinition[]> GetDocumentTypesAsync(CancellationToken cancellationToken);
    Task<DocumentTypeDefinition> GetDocumentTypeAsync(DocumentTypeId documentTypeId, CancellationToken cancellationToken);
    Task<DocumentType> CreateDocumentTypeAsync(DocumentType documentType, CancellationToken cancellationToken);
    Task<DocumentType> UpdateDocumentTypeAsync(DocumentType documentType, CancellationToken cancellationToken);
    Task DeleteDocumentTypeAsync(DocumentTypeId documentTypeId, CancellationToken cancellationToken);
}
