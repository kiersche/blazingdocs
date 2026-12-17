using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace blazingdocs.core.Model;

public class Category
{
    public int CategoryId { get; set; }
    [Column("Name")]
    public string CategoryName { get; set; } = null!;

    public ICollection<Document> Documents { get; set; } = [];

    public Domain.Category ToDomain()
    {
        return new(
        new(CategoryId),
        new(CategoryName));
    }

    public static Category FromDomain(Domain.Category category)
    {
        return new()
        {
            CategoryId = category.CategoryId.Value,
            CategoryName = category.CategoryName.Value
        };
    }
}
