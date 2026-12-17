using System.Threading;
using System.Threading.Tasks;
using blazingdocs.Domain.DocumentTypes;

namespace blazingdocs.Domain;

public interface IDocumentTypeRepository
{
    Task<DocumentTypeDefinition[]> GetDocumentTypesAsync(CancellationToken cancellationToken);
}
