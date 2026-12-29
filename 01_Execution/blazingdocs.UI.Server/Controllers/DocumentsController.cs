using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using blazingdocs.ApplicationServices.Documents;
using blazingdocs.Contracts.Documents;
using blazingdocs.Domain;
using blazingdocs.Domain.Documents;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;

namespace blazingdocs.UI.Server.Controllers;

[ApiController]
[Route("api/documents")]
public class DocumentsController(
    IDocumentApplicationService documentApplicationService,
    IDocumentImportApplicationService documentImportApplicationService) : ControllerBase
{
    private static readonly IContentTypeProvider ContentTypeProvider = new FileExtensionContentTypeProvider();

    [HttpPost("query")]
    public async Task<DocumentsResponseContract> QueryDocumentsAsync(
        DocumentQueryRequestContract request, CancellationToken cancellationToken)
    {
        return DocumentsResponseContract.FromDomain(
            await documentApplicationService.QueryDocumentsAsync(request.ToDomain(), cancellationToken));
    }

    [HttpGet]
    public async Task<DocumentsResponseContract> GetDocumentsAsync(CancellationToken cancellationToken)
    {
        return DocumentsResponseContract.FromDomain(await documentApplicationService.GetDocumentsAsync(cancellationToken));
    }

    [HttpGet("{documentId:int}")]
    [ActionName(nameof(GetDocumentAsync))]
    public async Task<ActionResult<DocumentResponseContract>> GetDocumentAsync(int documentId, CancellationToken cancellationToken)
    {
        Document? document = await documentApplicationService.GetDocumentAsync(new(documentId), cancellationToken);
        return document is null ? NotFound() : DocumentResponseContract.FromDomain(document);
    }

    [HttpPost]
    [RequestSizeLimit(105_000_000)]
    public async Task<ActionResult<ImportDocumentResponseContract>> ImportDocumentAsync(
        [FromForm(Name = "file")] IFormFile uploadedFile, CancellationToken cancellationToken)
    {
        if (Request.Headers["Sec-Fetch-Site"] == "cross-site")
        {
            return StatusCode(StatusCodes.Status403Forbidden);
        }

        OriginalFilename originalFilename = new(Path.GetFileName(uploadedFile.FileName.Replace('\\', '/')));
        await using Stream fileContent = uploadedFile.OpenReadStream();
        try
        {
            DocumentId documentId = await documentImportApplicationService.ImportDocumentAsync(
                new DocumentFile(originalFilename, fileContent), cancellationToken);
            return CreatedAtAction(nameof(GetDocumentAsync), new { documentId = documentId.Value },
                ImportDocumentResponseContract.FromDomain(documentId));
        }
        catch (DocumentValidationException invalidDocument)
        {
            return BadRequest(invalidDocument.Message);
        }
    }

    [HttpGet("{documentId:int}/file")]
    public async Task<IActionResult> GetDocumentFileAsync(int documentId, CancellationToken cancellationToken)
    {
        try
        {
            DocumentFile? documentFile = await documentApplicationService.OpenDocumentFileAsync(new(documentId), cancellationToken);
            if (documentFile is null)
            {
                return NotFound();
            }

            string originalFilename = documentFile.OriginalFilename.Value;
            if (!ContentTypeProvider.TryGetContentType(originalFilename, out string? mimeType))
            {
                mimeType = "application/octet-stream";
            }

            Response.Headers.XContentTypeOptions = "nosniff";
            Response.Headers.CacheControl = "private, no-store";
            return File(documentFile.FileContent, mimeType, originalFilename, enableRangeProcessing: true);
        }
        catch (IOException)
        {
            return Problem("Dokumentdatei nicht verfügbar.", statusCode: 503);
        }
    }

    [HttpPut("{documentId:int}/metadata")]
    public Task<ActionResult<DocumentResponseContract>> UpdateDocumentMetadataAsync(
        int documentId, UpdateDocumentMetadataRequestContract request, CancellationToken cancellationToken)
    {
        return ExecuteDocumentChangeAsync(token => documentApplicationService.UpdateDocumentMetadataAsync(
            new(documentId), request.ToDomain(), token), cancellationToken);
    }

    [HttpPost("{documentId:int}/update-metadata-and-review")]
    public Task<ActionResult<DocumentResponseContract>> UpdateDocumentMetadataAndReviewAsync(
        int documentId, UpdateDocumentMetadataRequestContract request, CancellationToken cancellationToken)
    {
        return ExecuteDocumentChangeAsync(token => documentApplicationService.UpdateDocumentMetadataAndReviewAsync(
            new(documentId), request.ToDomain(), token), cancellationToken);
    }

    [HttpPost("{documentId:int}/review")]
    public Task<ActionResult<DocumentResponseContract>> ReviewDocumentAsync(
        int documentId, DocumentReviewRequestContract request, CancellationToken cancellationToken)
    {
        return ExecuteDocumentChangeAsync(token => documentApplicationService.ReviewDocumentAsync(
            new(documentId), request.ToDomain(), token), cancellationToken);
    }

    [HttpPost("{documentId:int}/revoke-review")]
    public Task<ActionResult<DocumentResponseContract>> RevokeDocumentReviewAsync(
        int documentId, DocumentReviewRequestContract request, CancellationToken cancellationToken)
    {
        return ExecuteDocumentChangeAsync(token => documentApplicationService.RevokeDocumentReviewAsync(
            new(documentId), request.ToDomain(), token), cancellationToken);
    }

    private async Task<ActionResult<DocumentResponseContract>> ExecuteDocumentChangeAsync(
        Func<CancellationToken, Task<Document?>> changeDocumentAsync, CancellationToken cancellationToken)
    {
        try
        {
            Document? savedDocument = await changeDocumentAsync(cancellationToken);
            return savedDocument is null ? NotFound() : DocumentResponseContract.FromDomain(savedDocument);
        }
        catch (DocumentValidationException invalidMetadata)
        {
            return BadRequest(invalidMetadata.Message);
        }
        catch (DocumentConflictException)
        {
            return Conflict("Das Dokument wurde inzwischen geändert. Bitte neu öffnen.");
        }
    }
}
