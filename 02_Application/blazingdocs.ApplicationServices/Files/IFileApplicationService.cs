using System.IO;
using System.Threading;
using System.Threading.Tasks;
using blazingdocs.Domain;

namespace blazingdocs.ApplicationServices.Files;

public interface IFileApplicationService
{
    Task<StoredFile> StoreFileAsync(Domain.File fileDescriptor, Stream fileContent, CancellationToken cancellationToken);
}
