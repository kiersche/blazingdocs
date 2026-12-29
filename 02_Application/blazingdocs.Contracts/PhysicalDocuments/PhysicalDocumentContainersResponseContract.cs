using System.Collections.Generic;
using System.Linq;
using blazingdocs.Domain;
using blazingdocs.Domain.PhysicalDocuments;

namespace blazingdocs.Contracts.PhysicalDocuments;

public sealed class PhysicalDocumentContainersResponseContract : List<PhysicalDocumentContainerResponseContract>
{
    public PhysicalDocumentContainer[] ToDomain()
    {
        return this.Select(item => item.ToDomain()).ToArray();
    }

    public static PhysicalDocumentContainersResponseContract FromDomain(IEnumerable<PhysicalDocumentContainer> items)
    {
        return [.. items.Select(PhysicalDocumentContainerResponseContract.FromDomain)];
    }
}
