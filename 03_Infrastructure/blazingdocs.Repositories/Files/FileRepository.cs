using blazingdocs.Domain;
using Microsoft.Extensions.Options;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace blazingdocs.Repositories.Files;

internal class FileRepository : IFileRepository
{
    private readonly FileStorageConfiguration storage;
    private readonly IDateTimeProvider dateTimeProvider;

    public FileRepository(IOptions<FileStorageConfiguration> options, IDateTimeProvider dateTimeProvider)
    {
        storage = options.Value;
        this.dateTimeProvider = dateTimeProvider;
    }

    public async Task<RelativePath> StoreFileAsync(Stream fileContent, CancellationToken cancellationToken)
    {
        string storageDirectory = dateTimeProvider.Today.ToString("yyyy'/'MM'/'dd", CultureInfo.InvariantCulture);
        RelativePath relativePath;
        string targetFilePath;
        do
        {
            relativePath = new($"{storageDirectory}/{Path.GetRandomFileName()}");
            targetFilePath = storage.ResolveStoragePath(relativePath);
        } while (System.IO.File.Exists(targetFilePath));

        Directory.CreateDirectory(Path.GetDirectoryName(targetFilePath)!);
        FileStream targetFileStream = new(targetFilePath, FileMode.CreateNew);
        try
        {
            await using (targetFileStream)
            {
                await fileContent.CopyToAsync(targetFileStream, cancellationToken);
            }
        }
        catch
        {
            System.IO.File.Delete(targetFilePath);
            throw;
        }

        return relativePath;
    }

    public Stream OpenFile(RelativePath relativePath)
    {
        return System.IO.File.OpenRead(storage.ResolveStoragePath(relativePath));
    }

    public void DeleteFile(RelativePath relativePath)
    {
        System.IO.File.Delete(storage.ResolveStoragePath(relativePath));
    }
}
