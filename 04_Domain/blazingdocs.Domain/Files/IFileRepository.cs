using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace blazingdocs.Domain;

public interface IFileRepository
{
    Task<RelativePath> StoreFileAsync(Stream fileContent, CancellationToken cancellationToken);
    Stream OpenFile(RelativePath relativePath);
    void DeleteFile(RelativePath relativePath);
}
