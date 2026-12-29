using System.Threading;
using System.Threading.Tasks;
using blazingdocs.Domain;
using blazingdocs.Domain.Documents;
using blazingdocs.Domain.DocumentTypes;

namespace blazingdocs.ApplicationServices.Documents;

internal sealed class DocumentApplicationService(
    IDocumentRepository documentRepository,
    IDocumentTypeRepository documentTypeRepository,
    IFileRepository fileRepository,
    IDateTimeProvider dateTimeProvider) : IDocumentApplicationService
{
    public Task<DocumentListItem[]> QueryDocumentsAsync(DocumentQuery query, CancellationToken cancellationToken)
    {
        query.ValidateQuery();
        return documentRepository.QueryDocumentsAsync(query, cancellationToken);
    }

    public Task<DocumentListItem[]> GetDocumentsAsync(CancellationToken cancellationToken)
    {
        return documentRepository.GetDocumentsAsync(cancellationToken);
    }

    public Task<Document?> GetDocumentAsync(DocumentId documentId, CancellationToken cancellationToken)
    {
        return documentRepository.GetDocumentAsync(documentId, cancellationToken);
    }

    public Task<Document?> UpdateDocumentMetadataAsync(DocumentId documentId,
        DocumentMetadataUpdate update, CancellationToken cancellationToken)
    {
        return ApplyDocumentMetadataAsync(documentId, update, review: false, cancellationToken);
    }

    public Task<Document?> UpdateDocumentMetadataAndReviewAsync(DocumentId documentId,
        DocumentMetadataUpdate update, CancellationToken cancellationToken)
    {
        return ApplyDocumentMetadataAsync(documentId, update, review: true, cancellationToken);
    }

    private async Task<Document?> ApplyDocumentMetadataAsync(DocumentId documentId,
        DocumentMetadataUpdate update, bool review, CancellationToken cancellationToken)
    {
        Document? document = await GetDocumentAsync(documentId, cancellationToken);
        if (document is null)
        {
            return null;
        }

        DocumentTypeDefinition[] documentTypes = await documentTypeRepository.GetDocumentTypesAsync(cancellationToken);
        DocumentModifiedTime modifiedTime = document.DocumentModifiedTime.NextModifiedTime(dateTimeProvider.Now);
        Document updatedDocument = document.UpdateDocumentMetadata(update, documentTypes, modifiedTime);
        if (review)
        {
            updatedDocument = updatedDocument.ReviewDocument(modifiedTime);
        }

        return await documentRepository.UpdateDocumentAsync(
            updatedDocument, update.ExpectedDocumentModifiedTime, update, cancellationToken);
    }

    public Task<Document?> ReviewDocumentAsync(DocumentId documentId,
        DocumentModifiedTime expectedModifiedTime, CancellationToken cancellationToken)
    {
        return ChangeDocumentReviewAsync(documentId, expectedModifiedTime, review: true, cancellationToken);
    }

    public Task<Document?> RevokeDocumentReviewAsync(DocumentId documentId,
        DocumentModifiedTime expectedModifiedTime, CancellationToken cancellationToken)
    {
        return ChangeDocumentReviewAsync(documentId, expectedModifiedTime, review: false, cancellationToken);
    }

    private async Task<Document?> ChangeDocumentReviewAsync(DocumentId documentId,
        DocumentModifiedTime expectedModifiedTime, bool review, CancellationToken cancellationToken)
    {
        Document? document = await GetDocumentAsync(documentId, cancellationToken);
        if (document is null)
        {
            return null;
        }

        DocumentModifiedTime modifiedTime = document.DocumentModifiedTime.NextModifiedTime(dateTimeProvider.Now);
        Document updatedDocument = review
            ? document.ReviewDocument(modifiedTime)
            : document.RevokeDocumentReview(modifiedTime);
        return await documentRepository.UpdateDocumentAsync(updatedDocument, expectedModifiedTime, null, cancellationToken);
    }

    public async Task<DocumentFile?> OpenDocumentFileAsync(DocumentId documentId, CancellationToken cancellationToken)
    {
        StoredFile? storedFile = await documentRepository.GetDocumentFileAsync(documentId, cancellationToken);
        return storedFile is null ? null
            : new DocumentFile(storedFile.OriginalFilename, fileRepository.OpenFile(storedFile.RelativePath));
    }
}
