using System.Threading;
using System.Threading.Tasks;
using blazingdocs.Domain;

namespace blazingdocs.ApplicationServices.Categories;

public interface ICategoryApplicationService
{
    Task<Category[]> GetCategoriesAsync(CancellationToken cancellationToken);
    Task<Category> GetCategoryAsync(CategoryId categoryId, CancellationToken cancellationToken);
    Task<Category> CreateCategoryAsync(Category category, CancellationToken cancellationToken);
    Task<Category> UpdateCategoryAsync(Category category, CancellationToken cancellationToken);
    Task DeleteCategoryAsync(CategoryId categoryId, CancellationToken cancellationToken);
}
