using System;
using System.Threading;
using System.Threading.Tasks;
using blazingdocs.Domain;
using blazingdocs.Domain.Documents;

namespace blazingdocs.ApplicationServices.Documents;

internal sealed class DocumentApplicationService(
    IDocumentRepository documentRepository,
    IDocumentTypeRepository documentTypeRepository,
    IFileRepository fileRepository,
    IDateTimeProvider dateTimeProvider) : IDocumentApplicationService
{
    public Task<DocumentListItem[]> GetDocumentsAsync(CancellationToken cancellationToken) =>
        documentRepository.GetDocumentsAsync(cancellationToken);

    public Task<Document?> GetDocumentAsync(DocumentId documentId, CancellationToken cancellationToken) =>
        documentRepository.GetDocumentAsync(documentId, cancellationToken);

    public Task<Document?> UpdateDocumentMetadataAsync(DocumentId documentId,
        DocumentMetadataUpdate update, CancellationToken cancellationToken) =>
        ApplyDocumentMetadataAsync(documentId, update, review: false, cancellationToken);

    public Task<Document?> UpdateDocumentMetadataAndReviewAsync(DocumentId documentId,
        DocumentMetadataUpdate update, CancellationToken cancellationToken) =>
        ApplyDocumentMetadataAsync(documentId, update, review: true, cancellationToken);

    private async Task<Document?> ApplyDocumentMetadataAsync(DocumentId documentId,
        DocumentMetadataUpdate update, bool review, CancellationToken cancellationToken)
    {
        var document = await GetDocumentAsync(documentId, cancellationToken);
        if (document is null) return null;

        var documentTypes = await documentTypeRepository.GetDocumentTypesAsync(cancellationToken);
        var modifiedTime = document.DocumentModifiedTime.NextModifiedTime(dateTimeProvider.Now);
        var updatedDocument = document.UpdateDocumentMetadata(update, documentTypes, modifiedTime);
        if (review) updatedDocument = updatedDocument.ReviewDocument(modifiedTime);
        return await documentRepository.UpdateDocumentAsync(
            updatedDocument, update.ExpectedDocumentModifiedTime, cancellationToken);
    }

    public Task<Document?> ReviewDocumentAsync(DocumentId documentId,
        DocumentModifiedTime expectedModifiedTime, CancellationToken cancellationToken) =>
        ChangeDocumentReviewAsync(documentId, expectedModifiedTime, review: true, cancellationToken);

    public Task<Document?> RevokeDocumentReviewAsync(DocumentId documentId,
        DocumentModifiedTime expectedModifiedTime, CancellationToken cancellationToken) =>
        ChangeDocumentReviewAsync(documentId, expectedModifiedTime, review: false, cancellationToken);

    private async Task<Document?> ChangeDocumentReviewAsync(DocumentId documentId,
        DocumentModifiedTime expectedModifiedTime, bool review, CancellationToken cancellationToken)
    {
        var document = await GetDocumentAsync(documentId, cancellationToken);
        if (document is null) return null;

        var modifiedTime = document.DocumentModifiedTime.NextModifiedTime(dateTimeProvider.Now);
        var updatedDocument = review
            ? document.ReviewDocument(modifiedTime)
            : document.RevokeDocumentReview(modifiedTime);
        return await documentRepository.UpdateDocumentAsync(updatedDocument, expectedModifiedTime, cancellationToken);
    }

    public async Task<DocumentFile?> OpenDocumentFileAsync(DocumentId documentId, CancellationToken cancellationToken)
    {
        var storedFile = await documentRepository.GetDocumentFileAsync(documentId, cancellationToken);
        return storedFile is null ? null
            : new DocumentFile(storedFile.OriginalFilename, fileRepository.OpenFile(storedFile.RelativePath));
    }
}
