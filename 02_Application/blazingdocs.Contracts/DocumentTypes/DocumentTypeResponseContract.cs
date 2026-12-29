using blazingdocs.Domain;
using blazingdocs.Domain.DocumentTypes;

namespace blazingdocs.Contracts.DocumentTypes;

public sealed class DocumentTypeResponseContract
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public int? ParentId { get; init; }

    public DocumentType ToDomain()
    {
        return new(new(Id), new(Name), ParentId is null ? null : new(ParentId.Value), []);
    }

    public static DocumentTypeResponseContract FromDomain(DocumentType documentType)
    {
        return new()
        {
            Id = documentType.DocumentTypeId.Value,
            Name = documentType.DocumentTypeName.Value,
            ParentId = documentType.ParentDocumentTypeId?.Value
        };
    }
}
