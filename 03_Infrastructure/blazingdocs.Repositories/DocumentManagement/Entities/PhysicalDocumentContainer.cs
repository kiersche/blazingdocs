using System.Collections.Generic;

namespace blazingdocs.core.Model
{
    public class PhysicalDocumentContainer
    {
        public int PhysicalDocumentContainerId { get; set; }
        public string Name { get; set; } = null!;

        public int? ParentId { get; set; }
        public PhysicalDocumentContainer? Parent { get; set; }
        public ICollection<PhysicalDocumentContainer> Children { get; set; } = [];

        public ICollection<PhysicalDocument> PhysicalDocuments { get; set; } = [];
    }
}
