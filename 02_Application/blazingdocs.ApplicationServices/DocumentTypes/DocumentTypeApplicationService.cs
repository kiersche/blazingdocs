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
}
