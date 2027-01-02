using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace blazingdocs.core.Model;

public class PhysicalDocumentContainer
{
    public int PhysicalDocumentContainerId { get; set; }
    [Column("Name")]
    public string PhysicalDocumentContainerName { get; set; } = null!;

    public string Icon { get; set; } = Domain.PhysicalDocuments.PhysicalDocumentContainerIcon.Default;

    [Column("ParentId")]
    public int? ParentPhysicalDocumentContainerId { get; set; }
    public PhysicalDocumentContainer? Parent { get; set; }
    public ICollection<PhysicalDocumentContainer> Children { get; set; } = [];

    public ICollection<PhysicalDocument> PhysicalDocuments { get; set; } = [];

    public Domain.PhysicalDocuments.PhysicalDocumentContainer ToDomain()
    {
        return new(
            new(PhysicalDocumentContainerId),
            new(PhysicalDocumentContainerName),
            ParentPhysicalDocumentContainerId is { } parentId ? new(parentId) : null,
            new(Icon));
    }

    public static PhysicalDocumentContainer FromDomain(Domain.PhysicalDocuments.PhysicalDocumentContainer physicalDocumentContainer)
    {
        return new()
        {
            PhysicalDocumentContainerId = physicalDocumentContainer.PhysicalDocumentContainerId.Value,
            PhysicalDocumentContainerName = physicalDocumentContainer.PhysicalDocumentContainerName.Value,
            Icon = physicalDocumentContainer.Icon?.Value ?? Domain.PhysicalDocuments.PhysicalDocumentContainerIcon.Default,
            ParentPhysicalDocumentContainerId = physicalDocumentContainer.ParentPhysicalDocumentContainerId?.Value
        };
    }
}
