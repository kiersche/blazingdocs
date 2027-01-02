using blazingdocs.Domain.PhysicalDocuments;

namespace blazingdocs.Contracts.PhysicalDocuments;

public sealed class PhysicalDocumentContainerResponseContract
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public required string Icon { get; init; }
    public int? ParentId { get; init; }

    public PhysicalDocumentContainer ToDomain()
    {
        return new(new(Id), new(Name),
            ParentId is null ? null : new(ParentId.Value), new(Icon));
    }

    public static PhysicalDocumentContainerResponseContract FromDomain(PhysicalDocumentContainer physicalDocumentContainer)
    {
        return new()
        {
            Id = physicalDocumentContainer.PhysicalDocumentContainerId.Value,
            Icon = physicalDocumentContainer.Icon?.Value ?? PhysicalDocumentContainerIcon.Default,
            Name = physicalDocumentContainer.PhysicalDocumentContainerName.Value,
            ParentId = physicalDocumentContainer.ParentPhysicalDocumentContainerId?.Value
        };
    }
}
