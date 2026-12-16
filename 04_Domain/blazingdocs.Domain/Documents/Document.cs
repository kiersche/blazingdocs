using blazingdocs.Domain.PhysicalDocuments;
using blazingdocs.Domain.Propertys;
using blazingdocs.Domain.DocumentTypes;
using System.Collections.Generic;

namespace blazingdocs.Domain.Documents
{
    public record Document(
        DocumentId DocumentId,
        DocumentCreatedTime Created,
        DocumentModifiedTime Modified,

        PhysicalDocument? PhysicalDocument,
        DocumentType? DocumentType,
        IEnumerable<Property> Properties,
        IEnumerable<File> Files,
        IEnumerable<Category> Categories,
        System.DateTimeOffset? ReviewedAt = null);
}
