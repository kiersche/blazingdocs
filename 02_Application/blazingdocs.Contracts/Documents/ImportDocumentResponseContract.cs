using System.Text.Json.Serialization;
using blazingdocs.Domain.Documents;

namespace blazingdocs.Contracts.Documents;

public sealed class ImportDocumentResponseContract
{
    [JsonPropertyName("id")]
    public required int DocumentId { get; init; }

    public DocumentId ToDomain() => new(DocumentId);

    public static ImportDocumentResponseContract FromDomain(DocumentId documentId) =>
        new() { DocumentId = documentId.Value };
}
