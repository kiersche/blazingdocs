using blazingdocs.Domain;

namespace blazingdocs.Contracts.Categories;

public sealed class CategoryResponseContract
{
    public required int Id { get; init; }
    public required string Name { get; init; }

    public Category ToDomain()
    {
        return new(new(Id), new(Name));
    }

    public static CategoryResponseContract FromDomain(Category category)
    {
        return new()
        {
            Id = category.CategoryId.Value,
            Name = category.CategoryName.Value
        };
    }
}
