using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using blazingdocs.Domain;
using blazingdocs.Domain.Documents;

namespace blazingdocs.ApplicationServices.Documents;

internal sealed class DocumentImportApplicationService(
    IDocumentRepository documentRepository,
    IFileRepository fileRepository) : IDocumentImportApplicationService
{
    public async Task<DocumentId> ImportDocumentAsync(DocumentFile documentFile, CancellationToken cancellationToken)
    {
        (OriginalFilename originalFilename, Stream fileContent) = documentFile;
        byte[] fileHeader = new byte[Math.Min(DocumentFile.HeaderLength, fileContent.Length)];
        await fileContent.ReadExactlyAsync(fileHeader, cancellationToken);
        DocumentFile.ValidateFileHeader(originalFilename, fileHeader);

        fileContent.Position = 0;
        RelativePath relativePath = await fileRepository.StoreFileAsync(fileContent, cancellationToken);
        try
        {
            return await documentRepository.CreateDocumentAsync(originalFilename, relativePath, cancellationToken);
        }
        catch
        {
            fileRepository.DeleteFile(relativePath);
            throw;
        }
    }
}
