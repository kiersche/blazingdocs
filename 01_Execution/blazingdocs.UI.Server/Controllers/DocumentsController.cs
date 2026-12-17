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
public class DocumentsController(IInboxApplicationService inboxApplicationService) : ControllerBase
{
    private static readonly IContentTypeProvider ContentTypeProvider = new FileExtensionContentTypeProvider();

    [HttpGet]
    public async Task<InboxResponseContract> GetInboxItemsAsync(CancellationToken cancellationToken) =>
        InboxResponseContract.FromDomain(await inboxApplicationService.GetInboxItemsAsync(cancellationToken));

    [HttpGet("types")]
    public async Task<DocumentTypesResponseContract> GetDocumentTypesAsync(CancellationToken cancellationToken) =>
        DocumentTypesResponseContract.FromDomain(await inboxApplicationService.GetDocumentTypesAsync(cancellationToken));

    [HttpGet("{documentId:int}")]
    [ActionName(nameof(GetDocumentAsync))]
    public async Task<ActionResult<DocumentResponseContract>> GetDocumentAsync(int documentId, CancellationToken cancellationToken)
    {
        var document = await inboxApplicationService.GetDocumentAsync(new(documentId), cancellationToken);
        return document is null ? NotFound() : DocumentResponseContract.FromDomain(document);
    }

    [HttpPost]
    [RequestSizeLimit(105_000_000)]
    public async Task<ActionResult<ImportDocumentResponseContract>> ImportDocumentAsync(
        [FromForm(Name = "file")] IFormFile uploadedFile, CancellationToken cancellationToken)
    {
        if (Request.Headers["Sec-Fetch-Site"] == "cross-site")
            return StatusCode(StatusCodes.Status403Forbidden);

        var originalFilename = new OriginalFilename(Path.GetFileName(uploadedFile.FileName.Replace('\\', '/')));
        await using var fileContent = uploadedFile.OpenReadStream();
        try
        {
            var documentId = await inboxApplicationService.ImportDocumentAsync(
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
            var documentFile = await inboxApplicationService.OpenDocumentFileAsync(new(documentId), cancellationToken);
            if (documentFile is null) return NotFound();

            var originalFilename = documentFile.OriginalFilename.Value;
            if (!ContentTypeProvider.TryGetContentType(originalFilename, out var mimeType))
                mimeType = "application/octet-stream";

            Response.Headers.XContentTypeOptions = "nosniff";
            Response.Headers.CacheControl = "private, no-store";
            return File(documentFile.FileContent, mimeType, originalFilename, enableRangeProcessing: true);
        }
        catch (IOException)
        {
            return Problem("Dokumentdatei nicht verfügbar.", statusCode: 503);
        }
    }

    [HttpPut("{documentId:int}")]
    public async Task<ActionResult<DocumentResponseContract>> UpdateDocumentMetadataAsync(
        int documentId, UpdateDocumentMetadataRequestContract request, CancellationToken cancellationToken)
    {
        try
        {
            var savedDocument = await inboxApplicationService.UpdateDocumentMetadataAsync(
                new(documentId), request.ToDomain(), cancellationToken);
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
