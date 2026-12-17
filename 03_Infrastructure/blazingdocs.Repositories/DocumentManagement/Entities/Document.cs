using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace blazingdocs.core.Model;

public class Document
{
    public int DocumentId { get; set; }
    [Column("Created")]
    public DateTimeOffset DocumentCreatedTime { get; set; }
    [Column("Modified")]
    public DateTimeOffset DocumentModifiedTime { get; set; }
    [Column("ReviewedAt")]
    public DateTimeOffset? DocumentReviewedTime { get; set; }

    public PhysicalDocument? PhysicalDocument { get; set; }

    public int? DocumentTypeId { get; set; }
    public DocumentType? DocumentType { get; set; }

    public ICollection<Property> Properties { get; set; } = [];

    public ICollection<File> Files { get; set; } = [];

    public ICollection<Category> Categories { get; set; } = [];
}
