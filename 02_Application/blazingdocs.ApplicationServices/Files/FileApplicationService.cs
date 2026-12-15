using System.IO;
using blazingdocs.Domain;
using System.Threading.Tasks;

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

    public async Task<StoredFile> StoreFileAsync(Domain.File fileDescriptor, Stream fileContent)
    {
        RelativePath relativeStoredPath = await fileRepository.StoreFile(fileContent);

        StoredFileFactory storageCandidate = new(relativeStoredPath, fileDescriptor.OriginalFilename, fileDescriptor.Description);
        StoredFile storedFile = await documentRepository.SaveFileAsync(storageCandidate);

        return storedFile;
    }
}
