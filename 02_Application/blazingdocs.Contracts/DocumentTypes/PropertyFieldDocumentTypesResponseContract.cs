using System.Collections.Generic;
using System.Linq;
using blazingdocs.Domain.DocumentTypes;

namespace blazingdocs.Contracts.DocumentTypes;

public sealed class PropertyFieldDocumentTypesResponseContract : List<DocumentTypeResponseContract>
{
    public DocumentType[] ToDomain()
    {
        return this.Select(item => item.ToDomain()).ToArray();
    }

    public static PropertyFieldDocumentTypesResponseContract FromDomain(IEnumerable<DocumentType> documentTypes)
    {
        return [.. documentTypes.Select(DocumentTypeResponseContract.FromDomain)];
    }
}
