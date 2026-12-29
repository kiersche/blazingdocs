using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using blazingdocs.Domain;
using blazingdocs.core.Model;
using Microsoft.EntityFrameworkCore;
using DomainCategory = blazingdocs.Domain.Category;

namespace blazingdocs.Repositories;

internal sealed class CategoryRepository(IDmsDbContext dbContext) : ICategoryRepository
{
    public async Task<DomainCategory[]> GetCategoriesAsync(CancellationToken cancellationToken)
    {
        return await dbContext.Categories.AsNoTracking()
            .OrderBy(item => item.CategoryName).ThenBy(item => item.CategoryId)
            .Select(item => item.ToDomain()).ToArrayAsync(cancellationToken);
    }

    public async Task<DomainCategory> GetCategoryAsync(CategoryId categoryId, CancellationToken cancellationToken)
    {
        return (await dbContext.Categories.FindAsync([categoryId.Value], cancellationToken))?.ToDomain()
            ?? throw new CatalogEntryNotFoundException();
    }

    public async Task<DomainCategory> CreateCategoryAsync(DomainCategory category, CancellationToken cancellationToken)
    {
        core.Model.Category created = await CatalogTransaction.ExecuteChangeAsync(dbContext, async () =>
        {
            core.Model.Category entity = core.Model.Category.FromDomain(category);
            await dbContext.Categories.AddAsync(entity, cancellationToken);
            return entity;
        }, cancellationToken);
        return created.ToDomain();
    }

    public async Task<DomainCategory> UpdateCategoryAsync(DomainCategory category, CancellationToken cancellationToken)
    {
        CategoryId categoryId = category.CategoryId;
        core.Model.Category updated = await CatalogTransaction.ExecuteChangeAsync(dbContext, async () =>
        {
            core.Model.Category entity = await dbContext.Categories.FindAsync([categoryId.Value], cancellationToken)
                ?? throw new CatalogEntryNotFoundException();
            entity.CategoryName = category.CategoryName.Value;
            return entity;
        }, cancellationToken);
        return updated.ToDomain();
    }

    public async Task DeleteCategoryAsync(CategoryId categoryId, CancellationToken cancellationToken)
    {
        await CatalogTransaction.ExecuteChangeAsync(dbContext, async () =>
        {
            core.Model.Category entity = await dbContext.Categories.FindAsync([categoryId.Value], cancellationToken)
                ?? throw new CatalogEntryNotFoundException();
            CatalogRules.EnsureUnused(await dbContext.Categories.AnyAsync(item =>
                item.CategoryId == categoryId.Value &&
                (item.Documents.Any()), cancellationToken));
            return dbContext.Categories.Remove(entity);
        }, cancellationToken);
    }
}
