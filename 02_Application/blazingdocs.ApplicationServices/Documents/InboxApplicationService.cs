using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using blazingdocs.Domain;
using blazingdocs.Domain.Documents;
using blazingdocs.Domain.DocumentTypes;

namespace blazingdocs.ApplicationServices.Documents;

internal sealed class InboxApplicationService(
    IDocumentRepository documentRepository,
    IFileRepository fileRepository,
    IDateTimeProvider dateTimeProvider) : IInboxApplicationService
{
    public Task<InboxItem[]> GetInboxItemsAsync(CancellationToken cancellationToken) =>
        documentRepository.GetInboxItemsAsync(cancellationToken);

    public Task<DocumentTypeDefinition[]> GetDocumentTypesAsync(CancellationToken cancellationToken) =>
        documentRepository.GetDocumentTypesAsync(cancellationToken);

    public Task<Document?> GetDocumentAsync(DocumentId documentId, CancellationToken cancellationToken) =>
        documentRepository.GetDocumentAsync(documentId, cancellationToken);

    public async Task<Document?> UpdateDocumentMetadataAsync(DocumentId documentId,
        DocumentMetadataUpdate update, CancellationToken cancellationToken)
    {
        var document = await GetDocumentAsync(documentId, cancellationToken);
        if (document is null) return null;

        var documentTypes = await GetDocumentTypesAsync(cancellationToken);
        var modifiedTime = document.DocumentModifiedTime.NextModifiedTime(dateTimeProvider.Now);
        var updatedDocument = document.UpdateDocumentMetadata(update, documentTypes, modifiedTime);
        return await documentRepository.UpdateDocumentMetadataAsync(
            updatedDocument, update.ExpectedDocumentModifiedTime, cancellationToken);
    }

    public async Task<DocumentId> ImportDocumentAsync(DocumentFile documentFile, CancellationToken cancellationToken)
    {
        var (originalFilename, fileContent) = documentFile;
        var fileHeader = new byte[Math.Min(DocumentFile.HeaderLength, fileContent.Length)];
        await fileContent.ReadExactlyAsync(fileHeader, cancellationToken);
        DocumentFile.ValidateFileHeader(originalFilename, fileHeader);

        fileContent.Position = 0;
        var relativePath = await fileRepository.StoreFileAsync(fileContent, cancellationToken);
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

    public async Task<DocumentFile?> OpenDocumentFileAsync(DocumentId documentId, CancellationToken cancellationToken)
    {
        var storedFile = await documentRepository.GetDocumentFileAsync(documentId, cancellationToken);
        return storedFile is null ? null
            : new DocumentFile(storedFile.OriginalFilename, fileRepository.OpenFile(storedFile.RelativePath));
    }
}
