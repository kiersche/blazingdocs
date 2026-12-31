using blazingdocs.Domain;
using blazingdocs.Domain.DocumentTypes;

namespace blazingdocs.Contracts.DocumentTypes;

public sealed class DocumentTypeRequestContract
{
    public required string Name { get; init; }
    public required int ParentId { get; init; }

    public DocumentTypeConfigurationContract? Configuration { get; init; }

    public DocumentType ToDomain(int documentTypeId = 0)
    {
        return new(new(documentTypeId), new(CatalogRules.ValidateName(Name)), new(ParentId), [],
            Configuration?.ToDomain(documentTypeId));
    }

    public static DocumentTypeRequestContract FromDomain(DocumentType documentType)
    {
        return new()
        {
            Name = documentType.DocumentTypeName.Value,
            ParentId = documentType.ParentDocumentTypeId!.Value,
            Configuration = documentType.Configuration is null ? null : DocumentTypeConfigurationContract.FromDomain(documentType.Configuration)
        };
    }
}
