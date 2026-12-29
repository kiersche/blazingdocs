using System.Collections.Generic;
using System.Linq;
using blazingdocs.Domain;

namespace blazingdocs.Contracts.Categories;

public sealed class CategoriesResponseContract : List<CategoryResponseContract>
{
    public Category[] ToDomain()
    {
        return this.Select(item => item.ToDomain()).ToArray();
    }

    public static CategoriesResponseContract FromDomain(IEnumerable<Category> items)
    {
        return [.. items.Select(CategoryResponseContract.FromDomain)];
    }
}
