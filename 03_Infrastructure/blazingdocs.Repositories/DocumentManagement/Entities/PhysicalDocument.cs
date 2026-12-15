namespace blazingdocs.core.Model
{
    public class PhysicalDocument
    {
        public int PhysicalDocumentId { get; set; }
        public int? IndexInContainer { get; set; }

        public int PhysicalDocumentContainerId { get; set; }
        public PhysicalDocumentContainer PhysicalDocumentContainer { get; set; } = null!;

        public int DocumentId { get; set; }
        public Document Document { get; set; } = null!;
    }
}
