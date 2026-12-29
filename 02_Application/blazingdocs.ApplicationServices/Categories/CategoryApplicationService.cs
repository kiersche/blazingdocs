using System.Threading;
using System.Threading.Tasks;
using blazingdocs.Domain;

namespace blazingdocs.ApplicationServices.Categories;

internal sealed class CategoryApplicationService(ICategoryRepository categoryRepository)
    : ICategoryApplicationService
{
    public Task<Category[]> GetCategoriesAsync(CancellationToken cancellationToken)
    {
        return categoryRepository.GetCategoriesAsync(cancellationToken);
    }

    public Task<Category> GetCategoryAsync(CategoryId categoryId, CancellationToken cancellationToken)
    {
        return categoryRepository.GetCategoryAsync(categoryId, cancellationToken);
    }

    public Task<Category> CreateCategoryAsync(Category category, CancellationToken cancellationToken)
    {
        return categoryRepository.CreateCategoryAsync(category, cancellationToken);
    }

    public Task<Category> UpdateCategoryAsync(Category category, CancellationToken cancellationToken)
    {
        return categoryRepository.UpdateCategoryAsync(category, cancellationToken);
    }

    public Task DeleteCategoryAsync(CategoryId categoryId, CancellationToken cancellationToken)
    {
        return categoryRepository.DeleteCategoryAsync(categoryId, cancellationToken);
    }
}
