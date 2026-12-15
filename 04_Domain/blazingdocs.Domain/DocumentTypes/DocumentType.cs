using blazingdocs.Domain.Propertys;
using blazingdocs.Domain.Documents;
using System.Collections.Generic;

namespace blazingdocs.Domain.DocumentTypes
{
    public record DocumentType(
        DocumentTypeId DocumentTypeId,
        DocumentTypeName Name,

        ICollection<PropertyField> PropertyFields,

        DocumentType? Parent,
        IEnumerable<DocumentType> Children,
        IEnumerable<Document> Documents);
}
