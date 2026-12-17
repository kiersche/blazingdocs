using System.Threading;
using System.Threading.Tasks;
using blazingdocs.Domain.DocumentTypes;

namespace blazingdocs.ApplicationServices.DocumentTypes;

public interface IDocumentTypeApplicationService
{
    Task<DocumentTypeDefinition[]> GetDocumentTypesAsync(CancellationToken cancellationToken);
}
