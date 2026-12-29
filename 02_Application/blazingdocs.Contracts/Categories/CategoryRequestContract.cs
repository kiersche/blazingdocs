using blazingdocs.Domain;

namespace blazingdocs.Contracts.Categories;

public sealed class CategoryRequestContract
{
    public required string Name { get; init; }

    public Category ToDomain(int categoryId = 0)
    {
        return new(new(categoryId), new(CatalogRules.ValidateName(Name)));
    }

    public static CategoryRequestContract FromDomain(Category category)
    {
        return new()
        {
            Name = category.CategoryName.Value
        };
    }
}
