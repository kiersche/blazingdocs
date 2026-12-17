using System.IO;
using System.Threading;
using System.Threading.Tasks;
using blazingdocs.Domain;

namespace blazingdocs.ApplicationServices.Files;

internal class FileApplicationService : IFileApplicationService
{
    private readonly IDocumentRepository documentRepository;
    private readonly IFileRepository fileRepository;

    public FileApplicationService(IDocumentRepository documentRepository, IFileRepository fileRepository)
    {
        this.documentRepository = documentRepository;
        this.fileRepository = fileRepository;
    }

    public async Task<StoredFile> StoreFileAsync(Domain.File fileDescriptor, Stream fileContent, CancellationToken cancellationToken)
    {
        RelativePath relativeStoredPath = await fileRepository.StoreFileAsync(fileContent, cancellationToken);

        StoredFileFactory storageCandidate = new(relativeStoredPath, fileDescriptor.OriginalFilename, fileDescriptor.FileDescription);
        try
        {
            return await documentRepository.SaveFileAsync(storageCandidate, cancellationToken);
        }
        catch
        {
            fileRepository.DeleteFile(relativeStoredPath);
            throw;
        }
    }
}
