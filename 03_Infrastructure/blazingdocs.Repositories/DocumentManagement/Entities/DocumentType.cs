using System.Collections.Generic;

namespace blazingdocs.core.Model
{
    public class DocumentType
    {
        public int DocumentTypeId { get; set; }
        public string Name { get; set; } = null!;

        public ICollection<PropertyField> PropertyFields { get; set; } = [];

        public int? ParentId { get; set; }
        public DocumentType? Parent { get; set; }
        public ICollection<DocumentType> Children { get; set; } = [];

        public ICollection<Document> Documents { get; set; } = [];
    }
}
