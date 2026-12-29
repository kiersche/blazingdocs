using System.Threading;
using System.Threading.Tasks;
using blazingdocs.ApplicationServices.Categories;
using blazingdocs.Contracts.Categories;
using blazingdocs.Domain;
using Microsoft.AspNetCore.Mvc;

namespace blazingdocs.UI.Server.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController(ICategoryApplicationService categoryApplicationService) : ControllerBase
{
    [HttpGet]
    public async Task<CategoriesResponseContract> GetCategoriesAsync(CancellationToken cancellationToken)
    {
        return CategoriesResponseContract.FromDomain(
            await categoryApplicationService.GetCategoriesAsync(cancellationToken));
    }

    [HttpGet("{categoryId:int}")]
    [ActionName(nameof(GetCategoryAsync))]
    public async Task<CategoryResponseContract> GetCategoryAsync(
        int categoryId, CancellationToken cancellationToken)
    {
        return CategoryResponseContract.FromDomain(
            await categoryApplicationService.GetCategoryAsync(new(categoryId), cancellationToken));
    }

    [HttpPost]
    public async Task<ActionResult<CategoryResponseContract>> CreateCategoryAsync(
        CategoryRequestContract request, CancellationToken cancellationToken)
    {
        Category created = await categoryApplicationService.CreateCategoryAsync(request.ToDomain(), cancellationToken);
        return CreatedAtAction(nameof(GetCategoryAsync), new { categoryId = created.CategoryId.Value },
            CategoryResponseContract.FromDomain(created));
    }

    [HttpPut("{categoryId:int}")]
    public async Task<CategoryResponseContract> UpdateCategoryAsync(
        int categoryId, CategoryRequestContract request, CancellationToken cancellationToken)
    {
        return CategoryResponseContract.FromDomain(
            await categoryApplicationService.UpdateCategoryAsync(request.ToDomain(categoryId), cancellationToken));
    }

    [HttpDelete("{categoryId:int}")]
    public async Task<IActionResult> DeleteCategoryAsync(int categoryId, CancellationToken cancellationToken)
    {
        await categoryApplicationService.DeleteCategoryAsync(new(categoryId), cancellationToken);
        return NoContent();
    }
}
