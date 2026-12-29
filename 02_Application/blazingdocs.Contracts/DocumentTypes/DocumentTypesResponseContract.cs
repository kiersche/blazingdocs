using System.Collections.Generic;
using System.Linq;
using blazingdocs.Domain.DocumentTypes;

namespace blazingdocs.Contracts.DocumentTypes;

public sealed class DocumentTypesResponseContract : List<DocumentTypeDefinitionResponseContract>
{
    public DocumentTypeDefinition[] ToDomain()
    {
        return this.Select(item => item.ToDomain()).ToArray();
    }

    public static DocumentTypesResponseContract FromDomain(IEnumerable<DocumentTypeDefinition> documentTypes)
    {
        return [.. documentTypes.Select(DocumentTypeDefinitionResponseContract.FromDomain)];
    }
}
