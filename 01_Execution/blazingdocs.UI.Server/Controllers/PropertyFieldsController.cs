using System.Threading;
using System.Threading.Tasks;
using blazingdocs.ApplicationServices.DocumentTypes;
using blazingdocs.Contracts.DocumentTypes;
using blazingdocs.Domain.Propertys;
using Microsoft.AspNetCore.Mvc;

namespace blazingdocs.UI.Server.Controllers;

[ApiController]
[Route("api/property-fields")]
public class PropertyFieldsController(IPropertyFieldApplicationService propertyFieldApplicationService) : ControllerBase
{
    [HttpGet]
    public async Task<PropertyFieldsResponseContract> GetPropertyFieldsAsync(CancellationToken cancellationToken)
    {
        return PropertyFieldsResponseContract.FromDomain(
            await propertyFieldApplicationService.GetPropertyFieldsAsync(cancellationToken));
    }

    [HttpGet("{propertyFieldId:int}")]
    [ActionName(nameof(GetPropertyFieldAsync))]
    public async Task<PropertyFieldDefinitionResponseContract> GetPropertyFieldAsync(int propertyFieldId, CancellationToken cancellationToken)
    {
        return PropertyFieldDefinitionResponseContract.FromDomain(await propertyFieldApplicationService.GetPropertyFieldAsync(
            new(propertyFieldId), cancellationToken));
    }

    [HttpPost]
    public async Task<ActionResult<PropertyFieldDefinitionResponseContract>> CreatePropertyFieldAsync(
        PropertyFieldRequestContract request, CancellationToken cancellationToken)
    {
        PropertyFieldDefinition created = await propertyFieldApplicationService.CreatePropertyFieldAsync(
            request.ToDomain(), cancellationToken);
        return CreatedAtAction(nameof(GetPropertyFieldAsync), new { propertyFieldId = created.PropertyFieldId.Value },
            PropertyFieldDefinitionResponseContract.FromDomain(created));
    }

    [HttpPut("{propertyFieldId:int}")]
    public async Task<PropertyFieldDefinitionResponseContract> UpdatePropertyFieldAsync(int propertyFieldId,
        PropertyFieldRequestContract request, CancellationToken cancellationToken)
    {
        return PropertyFieldDefinitionResponseContract.FromDomain(await propertyFieldApplicationService.UpdatePropertyFieldAsync(
            request.ToDomain(propertyFieldId), cancellationToken));
    }

    [HttpPost("delete-unused")]
    public async Task<IActionResult> DeleteUnusedFieldsAsync(DeleteUnusedFieldsRequestContract request,
        CancellationToken cancellationToken)
    {
        await propertyFieldApplicationService.DeleteUnusedFieldsAsync(request.ToDomain(), cancellationToken);
        return NoContent();
    }

    [HttpDelete("{propertyFieldId:int}")]
    public async Task<IActionResult> DeletePropertyFieldAsync(int propertyFieldId, CancellationToken cancellationToken)
    {
        await propertyFieldApplicationService.DeletePropertyFieldAsync(new(propertyFieldId), cancellationToken);
        return NoContent();
    }

    [HttpGet("{propertyFieldId:int}/document-types")]
    public async Task<PropertyFieldDocumentTypesResponseContract> GetDocumentTypesForFieldAsync(int propertyFieldId,
        CancellationToken cancellationToken)
    {
        return PropertyFieldDocumentTypesResponseContract.FromDomain(
            await propertyFieldApplicationService.GetDocumentTypesForFieldAsync(new(propertyFieldId), cancellationToken));
    }
}
