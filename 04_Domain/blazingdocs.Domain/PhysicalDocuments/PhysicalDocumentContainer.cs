namespace blazingdocs.Domain.PhysicalDocuments;

public record PhysicalDocumentContainer(
    PhysicalDocumentContainerId PhysicalDocumentContainerId,
    PhysicalDocumentContainerName PhysicalDocumentContainerName,
    PhysicalDocumentContainerId? ParentPhysicalDocumentContainerId,
    PhysicalDocumentContainerIcon? Icon = null);
