using blazingdocs.Domain.Documents;
using System.Collections.Generic;

namespace blazingdocs.Domain
{
    public record Category(
        CategoryId CategoryId,
        CategoryName Name,
        IEnumerable<Document> Documents);
}
