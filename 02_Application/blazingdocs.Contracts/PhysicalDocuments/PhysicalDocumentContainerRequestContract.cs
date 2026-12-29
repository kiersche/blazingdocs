using blazingdocs.Domain;
using blazingdocs.Domain.PhysicalDocuments;

namespace blazingdocs.Contracts.PhysicalDocuments;

public sealed class PhysicalDocumentContainerRequestContract
{
    public required string Name { get; init; }
    public int? ParentId { get; init; }

    public PhysicalDocumentContainer ToDomain(int physicalDocumentContainerId = 0)
    {
        return new(new(physicalDocumentContainerId), new(CatalogRules.ValidateName(Name)), ParentId is null ? null : new(ParentId.Value));
    }

    public static PhysicalDocumentContainerRequestContract FromDomain(PhysicalDocumentContainer physicalDocumentContainer)
    {
        return new()
        {
            Name = physicalDocumentContainer.PhysicalDocumentContainerName.Value,
            ParentId = physicalDocumentContainer.ParentPhysicalDocumentContainerId?.Value
        };
    }
}
