namespace blazingdocs.core.Model;

public class PhysicalDocument
{
    public int PhysicalDocumentId { get; set; }
    public int? IndexInContainer { get; set; }

    public int PhysicalDocumentContainerId { get; set; }
    public PhysicalDocumentContainer PhysicalDocumentContainer { get; set; } = null!;

    public int DocumentId { get; set; }
    public Document Document { get; set; } = null!;

    public Domain.PhysicalDocuments.PhysicalDocument ToDomain()
    {
        return new(
        new(PhysicalDocumentId),
        IndexInContainer is { } indexInContainer ? new(indexInContainer) : null,
        PhysicalDocumentContainer.ToDomain());
    }

    public static PhysicalDocument FromDomain(Domain.PhysicalDocuments.PhysicalDocument physicalDocument,
        Domain.Documents.DocumentId documentId)
    {
        return new()
        {
            DocumentId = documentId.Value,
            PhysicalDocumentId = physicalDocument.PhysicalDocumentId.Value,
            IndexInContainer = physicalDocument.IndexInContainer?.Value,
            PhysicalDocumentContainerId = physicalDocument.PhysicalDocumentContainer.PhysicalDocumentContainerId.Value,
            PhysicalDocumentContainer = PhysicalDocumentContainer.FromDomain(physicalDocument.PhysicalDocumentContainer)
        };
    }
}
