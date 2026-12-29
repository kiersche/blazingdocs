using System.Threading;
using System.Threading.Tasks;
using blazingdocs.Domain;
using blazingdocs.Domain.DocumentTypes;

namespace blazingdocs.ApplicationServices.DocumentTypes;

internal sealed class DocumentTypeApplicationService(IDocumentTypeRepository documentTypeRepository)
    : IDocumentTypeApplicationService
{
    public Task<DocumentTypeDefinition[]> GetDocumentTypesAsync(CancellationToken cancellationToken)
    {
        return documentTypeRepository.GetDocumentTypesAsync(cancellationToken);
    }

    public Task<DocumentTypeDefinition> GetDocumentTypeAsync(DocumentTypeId documentTypeId, CancellationToken cancellationToken)
    {
        return documentTypeRepository.GetDocumentTypeAsync(documentTypeId, cancellationToken);
    }

    public Task<DocumentType> CreateDocumentTypeAsync(DocumentType documentType, CancellationToken cancellationToken)
    {
        return documentTypeRepository.CreateDocumentTypeAsync(documentType, cancellationToken);
    }

    public Task<DocumentType> UpdateDocumentTypeAsync(DocumentType documentType, CancellationToken cancellationToken)
    {
        return documentTypeRepository.UpdateDocumentTypeAsync(documentType, cancellationToken);
    }

    public Task DeleteDocumentTypeAsync(DocumentTypeId documentTypeId, CancellationToken cancellationToken)
    {
        return documentTypeRepository.DeleteDocumentTypeAsync(documentTypeId, cancellationToken);
    }
}
