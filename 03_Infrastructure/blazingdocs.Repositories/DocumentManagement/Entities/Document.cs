using System;
using System.Collections.Generic;

namespace blazingdocs.core.Model
{
    public class Document
    {
        public int DocumentId { get; set; }
        public DateTime Created { get; set; }
        public DateTime Modified { get; set; }
        public DateTimeOffset? ReviewedAt { get; set; }

        public PhysicalDocument? PhysicalDocument { get; set; }

        public int? DocumentTypeId { get; set; }
        public DocumentType? DocumentType { get; set; }

        public ICollection<Property> Properties { get; set; } = [];
        
        public ICollection<File> Files { get; set; } = [];

        public ICollection<Category> Categories { get; set; } = [];
    }
}
