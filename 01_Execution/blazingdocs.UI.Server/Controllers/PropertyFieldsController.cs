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
public class PropertyFieldsController(IPropertyFieldApplicationService propertyFieldApplicationService) : ControllerBase
{
    [HttpGet]
    public async Task<PropertyFieldsResponseContract> GetPropertyFieldsAsync(int documentTypeId, CancellationToken cancellationToken)
    {
        return PropertyFieldsResponseContract.FromDomain(
            await propertyFieldApplicationService.GetPropertyFieldsAsync(new(documentTypeId), cancellationToken));
    }

    [HttpGet("{propertyFieldId:int}")]
    [ActionName(nameof(GetPropertyFieldAsync))]
    public async Task<PropertyFieldResponseContract> GetPropertyFieldAsync(int documentTypeId, int propertyFieldId, CancellationToken cancellationToken)
    {
        return PropertyFieldResponseContract.FromDomain(await propertyFieldApplicationService.GetPropertyFieldAsync(
            new(documentTypeId), new(propertyFieldId), cancellationToken));
    }

    [HttpPost]
    public async Task<ActionResult<PropertyFieldResponseContract>> CreatePropertyFieldAsync(int documentTypeId,
        PropertyFieldRequestContract request, CancellationToken cancellationToken)
    {
        PropertyField created = await propertyFieldApplicationService.CreatePropertyFieldAsync(
            new(documentTypeId), request.ToDomain(), cancellationToken);
        return CreatedAtAction(nameof(GetPropertyFieldAsync), new { documentTypeId, propertyFieldId = created.PropertyFieldId.Value },
            PropertyFieldResponseContract.FromDomain(created));
    }

    [HttpPut("{propertyFieldId:int}")]
    public async Task<PropertyFieldResponseContract> UpdatePropertyFieldAsync(int documentTypeId, int propertyFieldId,
        PropertyFieldRequestContract request, CancellationToken cancellationToken)
    {
        return PropertyFieldResponseContract.FromDomain(await propertyFieldApplicationService.UpdatePropertyFieldAsync(
            new(documentTypeId), request.ToDomain(propertyFieldId), cancellationToken));
    }

    [HttpDelete("{propertyFieldId:int}")]
    public async Task<IActionResult> DeletePropertyFieldAsync(int documentTypeId, int propertyFieldId, CancellationToken cancellationToken)
    {
        await propertyFieldApplicationService.DeletePropertyFieldAsync(new(documentTypeId), new(propertyFieldId), cancellationToken);
        return NoContent();
    }

    [HttpGet("overrides")]
    public async Task<PropertyFieldOverridesResponseContract> GetPropertyFieldOverridesAsync(
        int documentTypeId, CancellationToken cancellationToken)
    {
        return PropertyFieldOverridesResponseContract.FromDomain(
            await propertyFieldApplicationService.GetPropertyFieldOverridesAsync(new(documentTypeId), cancellationToken));
    }

    [HttpGet("{propertyFieldId:int}/override")]
    [ActionName(nameof(GetPropertyFieldOverrideAsync))]
    public async Task<ActionResult<PropertyFieldOverrideResponseContract>> GetPropertyFieldOverrideAsync(
        int documentTypeId, int propertyFieldId, CancellationToken cancellationToken)
    {
        PropertyFieldOverride[] overrides = await propertyFieldApplicationService.GetPropertyFieldOverridesAsync(
            new(documentTypeId), cancellationToken);
        PropertyFieldOverride? fieldOverride = overrides.SingleOrDefault(item => item.PropertyFieldId.Value == propertyFieldId);
        return fieldOverride is null ? NotFound() : PropertyFieldOverrideResponseContract.FromDomain(fieldOverride);
    }

    [HttpPost("{propertyFieldId:int}/override")]
    public async Task<IActionResult> CreatePropertyFieldOverrideAsync(int documentTypeId, int propertyFieldId,
        PropertyFieldOverrideRequestContract request, CancellationToken cancellationToken)
    {
        PropertyFieldOverride fieldOverride = request.ToDomain(documentTypeId, propertyFieldId);
        await propertyFieldApplicationService.CreatePropertyFieldOverrideAsync(new(documentTypeId), fieldOverride, cancellationToken);
        return CreatedAtAction(nameof(GetPropertyFieldOverrideAsync), new { documentTypeId, propertyFieldId },
            PropertyFieldOverrideResponseContract.FromDomain(fieldOverride));
    }

    [HttpPut("{propertyFieldId:int}/override")]
    public async Task<IActionResult> UpdatePropertyFieldOverrideAsync(int documentTypeId, int propertyFieldId,
        PropertyFieldOverrideRequestContract request, CancellationToken cancellationToken)
    {
        await propertyFieldApplicationService.UpdatePropertyFieldOverrideAsync(
            new(documentTypeId), request.ToDomain(documentTypeId, propertyFieldId), cancellationToken);
        return NoContent();
    }

    [HttpDelete("{propertyFieldId:int}/override")]
    public async Task<IActionResult> DeletePropertyFieldOverrideAsync(int documentTypeId, int propertyFieldId, CancellationToken cancellationToken)
    {
        await propertyFieldApplicationService.DeletePropertyFieldOverrideAsync(
            new(documentTypeId), new(propertyFieldId), cancellationToken);
        return NoContent();
    }
}
