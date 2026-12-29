using System.Threading;
using System.Threading.Tasks;
using blazingdocs.ApplicationServices.PhysicalDocuments;
using blazingdocs.Contracts.PhysicalDocuments;
using blazingdocs.Domain;
using blazingdocs.Domain.PhysicalDocuments;
using Microsoft.AspNetCore.Mvc;

namespace blazingdocs.UI.Server.Controllers;

[ApiController]
[Route("api/physical-document-containers")]
public class PhysicalDocumentContainersController(IPhysicalDocumentContainerApplicationService physicalDocumentContainerApplicationService) : ControllerBase
{
    [HttpGet]
    public async Task<PhysicalDocumentContainersResponseContract> GetPhysicalDocumentContainersAsync(CancellationToken cancellationToken)
    {
        return PhysicalDocumentContainersResponseContract.FromDomain(
            await physicalDocumentContainerApplicationService.GetPhysicalDocumentContainersAsync(cancellationToken));
    }

    [HttpGet("{physicalDocumentContainerId:int}")]
    [ActionName(nameof(GetPhysicalDocumentContainerAsync))]
    public async Task<PhysicalDocumentContainerResponseContract> GetPhysicalDocumentContainerAsync(
        int physicalDocumentContainerId, CancellationToken cancellationToken)
    {
        return PhysicalDocumentContainerResponseContract.FromDomain(
            await physicalDocumentContainerApplicationService.GetPhysicalDocumentContainerAsync(new(physicalDocumentContainerId), cancellationToken));
    }

    [HttpPost]
    public async Task<ActionResult<PhysicalDocumentContainerResponseContract>> CreatePhysicalDocumentContainerAsync(
        PhysicalDocumentContainerRequestContract request, CancellationToken cancellationToken)
    {
        PhysicalDocumentContainer created = await physicalDocumentContainerApplicationService.CreatePhysicalDocumentContainerAsync(request.ToDomain(), cancellationToken);
        return CreatedAtAction(nameof(GetPhysicalDocumentContainerAsync), new { physicalDocumentContainerId = created.PhysicalDocumentContainerId.Value },
            PhysicalDocumentContainerResponseContract.FromDomain(created));
    }

    [HttpPut("{physicalDocumentContainerId:int}")]
    public async Task<PhysicalDocumentContainerResponseContract> UpdatePhysicalDocumentContainerAsync(
        int physicalDocumentContainerId, PhysicalDocumentContainerRequestContract request, CancellationToken cancellationToken)
    {
        return PhysicalDocumentContainerResponseContract.FromDomain(
            await physicalDocumentContainerApplicationService.UpdatePhysicalDocumentContainerAsync(request.ToDomain(physicalDocumentContainerId), cancellationToken));
    }

    [HttpDelete("{physicalDocumentContainerId:int}")]
    public async Task<IActionResult> DeletePhysicalDocumentContainerAsync(int physicalDocumentContainerId, CancellationToken cancellationToken)
    {
        await physicalDocumentContainerApplicationService.DeletePhysicalDocumentContainerAsync(new(physicalDocumentContainerId), cancellationToken);
        return NoContent();
    }
}
