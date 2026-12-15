using System.Collections.Generic;

namespace blazingdocs.Domain.PhysicalDocuments
{
    public record PhysicalDocumentContainer(
        PhysicalDocumentContainerId PhysicalDocumentContainerId,
        PhysicalDocumentContainerName Name,
        PhysicalDocumentContainer? Parent,
        IEnumerable<PhysicalDocumentContainer> Children,
        IEnumerable<PhysicalDocument> PhysicalDocuments);
}
