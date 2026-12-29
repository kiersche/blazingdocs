using System.Threading;
using System.Threading.Tasks;
using blazingdocs.ApplicationServices.DocumentTypes;
using blazingdocs.Contracts.DocumentTypes;
using blazingdocs.Domain;
using blazingdocs.Domain.DocumentTypes;
using Microsoft.AspNetCore.Mvc;

namespace blazingdocs.UI.Server.Controllers;

[ApiController]
[Route("api/document-types")]
public class DocumentTypesController(IDocumentTypeApplicationService documentTypeApplicationService) : ControllerBase
{
    [HttpGet]
    public async Task<DocumentTypesResponseContract> GetDocumentTypesAsync(CancellationToken cancellationToken)
    {
        return DocumentTypesResponseContract.FromDomain(
            await documentTypeApplicationService.GetDocumentTypesAsync(cancellationToken));
    }

    [HttpGet("{documentTypeId:int}")]
    [ActionName(nameof(GetDocumentTypeAsync))]
    public async Task<DocumentTypeDefinitionResponseContract> GetDocumentTypeAsync(
        int documentTypeId, CancellationToken cancellationToken)
    {
        return DocumentTypeDefinitionResponseContract.FromDomain(
            await documentTypeApplicationService.GetDocumentTypeAsync(new(documentTypeId), cancellationToken));
    }

    [HttpPost]
    public async Task<ActionResult<DocumentTypeResponseContract>> CreateDocumentTypeAsync(
        DocumentTypeRequestContract request, CancellationToken cancellationToken)
    {
        DocumentType created = await documentTypeApplicationService.CreateDocumentTypeAsync(request.ToDomain(), cancellationToken);
        return CreatedAtAction(nameof(GetDocumentTypeAsync), new { documentTypeId = created.DocumentTypeId.Value },
            DocumentTypeResponseContract.FromDomain(created));
    }

    [HttpPut("{documentTypeId:int}")]
    public async Task<DocumentTypeResponseContract> UpdateDocumentTypeAsync(
        int documentTypeId, DocumentTypeRequestContract request, CancellationToken cancellationToken)
    {
        return DocumentTypeResponseContract.FromDomain(
            await documentTypeApplicationService.UpdateDocumentTypeAsync(request.ToDomain(documentTypeId), cancellationToken));
    }

    [HttpDelete("{documentTypeId:int}")]
    public async Task<IActionResult> DeleteDocumentTypeAsync(int documentTypeId, CancellationToken cancellationToken)
    {
        await documentTypeApplicationService.DeleteDocumentTypeAsync(new(documentTypeId), cancellationToken);
        return NoContent();
    }
}
