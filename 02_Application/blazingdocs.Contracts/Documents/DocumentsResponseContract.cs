using System.Collections.Generic;
using System.Linq;
using blazingdocs.Domain.Documents;

namespace blazingdocs.Contracts.Documents;

public sealed class DocumentsResponseContract : List<DocumentListItemContract>
{
    public DocumentListItem[] ToDomain()
    {
        return this.Select(item => item.ToDomain()).ToArray();
    }

    public static DocumentsResponseContract FromDomain(IEnumerable<DocumentListItem> documentListItems)
    {
        return [.. documentListItems.Select(DocumentListItemContract.FromDomain)];
    }
}
