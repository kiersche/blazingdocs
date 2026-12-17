using System.Collections.Generic;
using System.Linq;
using blazingdocs.Domain.Documents;

namespace blazingdocs.Contracts.Documents;

public sealed class InboxResponseContract : List<InboxItemContract>
{
    public InboxItem[] ToDomain() => this.Select(item => item.ToDomain()).ToArray();

    public static InboxResponseContract FromDomain(IEnumerable<InboxItem> inboxItems) =>
        [.. inboxItems.Select(InboxItemContract.FromDomain)];
}
