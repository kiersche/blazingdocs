using System.Collections.Generic;
using System.Linq;
using blazingdocs.Domain.DocumentTypes;

namespace blazingdocs.Contracts.DocumentTypes;

public sealed class DocumentTypesResponseContract : List<DocumentTypeContract>
{
    public DocumentTypeDefinition[] ToDomain() => this.Select(item => item.ToDomain()).ToArray();

    public static DocumentTypesResponseContract FromDomain(IEnumerable<DocumentTypeDefinition> documentTypes) =>
        [.. documentTypes.Select(DocumentTypeContract.FromDomain)];
}
