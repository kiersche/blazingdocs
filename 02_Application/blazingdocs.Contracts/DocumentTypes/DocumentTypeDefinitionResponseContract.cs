using System.Linq;
using System.Text.Json.Serialization;
using blazingdocs.Domain.DocumentTypes;

namespace blazingdocs.Contracts.DocumentTypes;

public sealed class DocumentTypeDefinitionResponseContract
{
    [JsonPropertyName("id")]
    public required int DocumentTypeId { get; init; }

    [JsonPropertyName("name")]
    public required string DocumentTypeName { get; init; }

    [JsonPropertyName("parentId")]
    public int? ParentDocumentTypeId { get; init; }

    [JsonPropertyName("ancestors")]
    public required int[] AncestorDocumentTypeIds { get; init; }

    [JsonPropertyName("fields")]
    public required PropertyFieldResponseContract[] PropertyFields { get; init; }

    public DocumentTypeDefinition ToDomain()
    {
        return new(
        new(DocumentTypeId),
        new(DocumentTypeName),
        ParentDocumentTypeId is null ? null : new(ParentDocumentTypeId.Value),
        AncestorDocumentTypeIds.Select(documentTypeId => new DocumentTypeId(documentTypeId)).ToArray(),
        PropertyFields.Select(field => field.ToDomain()).ToArray());
    }

    public static DocumentTypeDefinitionResponseContract FromDomain(DocumentTypeDefinition documentTypeDefinition)
    {
        return new()
        {
            DocumentTypeId = documentTypeDefinition.DocumentTypeId.Value,
            DocumentTypeName = documentTypeDefinition.DocumentTypeName.Value,
            ParentDocumentTypeId = documentTypeDefinition.ParentDocumentTypeId?.Value,
            AncestorDocumentTypeIds = documentTypeDefinition.AncestorDocumentTypeIds.Select(documentTypeId => documentTypeId.Value).ToArray(),
            PropertyFields = documentTypeDefinition.PropertyFields.Select(PropertyFieldResponseContract.FromDomain).ToArray()
        };
    }
}
