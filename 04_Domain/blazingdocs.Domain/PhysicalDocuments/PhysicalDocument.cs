using blazingdocs.Domain.Documents;

namespace blazingdocs.Domain.PhysicalDocuments
{
    public record PhysicalDocument(
        PhysicalDocumentId PhysicalDocumentId,
        IndexInContainer? IndexInContainer,
        PhysicalDocumentContainer PhysicalDocumentContainer,
        Document Document);
}
