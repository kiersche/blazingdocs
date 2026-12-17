using System.Threading;
using System.Threading.Tasks;
using blazingdocs.Domain.Documents;

namespace blazingdocs.ApplicationServices.Documents;

public interface IDocumentImportApplicationService
{
    Task<DocumentId> ImportDocumentAsync(DocumentFile documentFile, CancellationToken cancellationToken);
}
