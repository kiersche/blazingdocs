using System.Threading;
using System.Threading.Tasks;
using blazingdocs.ApplicationServices.DocumentTypes;
using blazingdocs.Contracts.DocumentTypes;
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
}
