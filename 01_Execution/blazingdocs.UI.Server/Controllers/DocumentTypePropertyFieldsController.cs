using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using blazingdocs.ApplicationServices.DocumentTypes;
using blazingdocs.Contracts.DocumentTypes;
using blazingdocs.Domain.Propertys;
using Microsoft.AspNetCore.Mvc;

namespace blazingdocs.UI.Server.Controllers;

[ApiController]
[Route("api/document-types/{documentTypeId:int}/property-fields")]
public class DocumentTypePropertyFieldsController(IDocumentTypePropertyFieldApplicationService assignmentService) : ControllerBase
{
    [HttpGet]
    public async Task<PropertyFieldAssignmentsResponseContract> GetPropertyFieldAssignmentsAsync(int documentTypeId, CancellationToken cancellationToken)
    {
        return PropertyFieldAssignmentsResponseContract.FromDomain(
            await assignmentService.GetPropertyFieldAssignmentsAsync(new(documentTypeId), cancellationToken));
    }

    [HttpGet("{propertyFieldId:int}")]
    [ActionName(nameof(GetPropertyFieldAssignmentAsync))]
    public async Task<PropertyFieldAssignmentResponseContract> GetPropertyFieldAssignmentAsync(int documentTypeId, int propertyFieldId, CancellationToken cancellationToken)
    {
        return PropertyFieldAssignmentResponseContract.FromDomain(await assignmentService.GetPropertyFieldAssignmentAsync(
            new(documentTypeId), new(propertyFieldId), cancellationToken));
    }

    [HttpPost]
    public async Task<ActionResult<PropertyFieldAssignmentResponseContract>> CreatePropertyFieldAssignmentAsync(int documentTypeId,
        PropertyFieldAssignmentRequestContract request, CancellationToken cancellationToken)
    {
        PropertyFieldAssignment created = await assignmentService.CreatePropertyFieldAssignmentAsync(
            new(documentTypeId), request.ToDomain(), cancellationToken);
        return CreatedAtAction(nameof(GetPropertyFieldAssignmentAsync), new { documentTypeId, propertyFieldId = created.PropertyFieldId.Value },
            PropertyFieldAssignmentResponseContract.FromDomain(created));
    }

    [HttpPut("{propertyFieldId:int}")]
    public async Task<PropertyFieldAssignmentResponseContract> UpdatePropertyFieldAssignmentAsync(int documentTypeId, int propertyFieldId,
        PropertyFieldAssignmentRequestContract request, CancellationToken cancellationToken)
    {
        return PropertyFieldAssignmentResponseContract.FromDomain(await assignmentService.UpdatePropertyFieldAssignmentAsync(
            new(documentTypeId), request.ToDomain(propertyFieldId), cancellationToken));
    }

    [HttpDelete("{propertyFieldId:int}")]
    public async Task<IActionResult> DeletePropertyFieldAssignmentAsync(int documentTypeId, int propertyFieldId, CancellationToken cancellationToken)
    {
        await assignmentService.DeletePropertyFieldAssignmentAsync(new(documentTypeId), new(propertyFieldId), cancellationToken);
        return NoContent();
    }

    [HttpGet("overrides")]
    public async Task<PropertyFieldOverridesResponseContract> GetPropertyFieldOverridesAsync(
        int documentTypeId, CancellationToken cancellationToken)
    {
        return PropertyFieldOverridesResponseContract.FromDomain(
            await assignmentService.GetPropertyFieldOverridesAsync(new(documentTypeId), cancellationToken));
    }

    [HttpGet("{propertyFieldId:int}/override")]
    [ActionName(nameof(GetPropertyFieldOverrideAsync))]
    public async Task<ActionResult<PropertyFieldOverrideResponseContract>> GetPropertyFieldOverrideAsync(
        int documentTypeId, int propertyFieldId, CancellationToken cancellationToken)
    {
        PropertyFieldOverride[] overrides = await assignmentService.GetPropertyFieldOverridesAsync(
            new(documentTypeId), cancellationToken);
        PropertyFieldOverride? fieldOverride = overrides.SingleOrDefault(item => item.PropertyFieldId.Value == propertyFieldId);
        return fieldOverride is null ? NotFound() : PropertyFieldOverrideResponseContract.FromDomain(fieldOverride);
    }

    [HttpPost("{propertyFieldId:int}/override")]
    public async Task<IActionResult> CreatePropertyFieldOverrideAsync(int documentTypeId, int propertyFieldId,
        PropertyFieldOverrideRequestContract request, CancellationToken cancellationToken)
    {
        PropertyFieldOverride fieldOverride = request.ToDomain(documentTypeId, propertyFieldId);
        await assignmentService.CreatePropertyFieldOverrideAsync(new(documentTypeId), fieldOverride, cancellationToken);
        return CreatedAtAction(nameof(GetPropertyFieldOverrideAsync), new { documentTypeId, propertyFieldId },
            PropertyFieldOverrideResponseContract.FromDomain(fieldOverride));
    }

    [HttpPut("{propertyFieldId:int}/override")]
    public async Task<IActionResult> UpdatePropertyFieldOverrideAsync(int documentTypeId, int propertyFieldId,
        PropertyFieldOverrideRequestContract request, CancellationToken cancellationToken)
    {
        await assignmentService.UpdatePropertyFieldOverrideAsync(
            new(documentTypeId), request.ToDomain(documentTypeId, propertyFieldId), cancellationToken);
        return NoContent();
    }

    [HttpDelete("{propertyFieldId:int}/override")]
    public async Task<IActionResult> DeletePropertyFieldOverrideAsync(int documentTypeId, int propertyFieldId, CancellationToken cancellationToken)
    {
        await assignmentService.DeletePropertyFieldOverrideAsync(
            new(documentTypeId), new(propertyFieldId), cancellationToken);
        return NoContent();
    }
}
