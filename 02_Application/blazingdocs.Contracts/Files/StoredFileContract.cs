using System.Text.Json.Serialization;

namespace blazingdocs.Contracts.Files;

public sealed class StoredFileContract
{
    public required int FileId { get; init; }

    public required string OriginalFilename { get; init; }

    [JsonPropertyName("description")]
    public string? FileDescription { get; init; }

    public Domain.StoredFileInfo ToDomain()
    {
        return new(
        new(FileId),
        new(OriginalFilename),
        FileDescription is null ? null : new(FileDescription));
    }

    public static StoredFileContract FromDomain(Domain.StoredFileInfo storedFileInfo)
    {
        return new()
        {
            FileId = storedFileInfo.FileId.Value,
            OriginalFilename = storedFileInfo.OriginalFilename.Value,
            FileDescription = storedFileInfo.FileDescription?.Value
        };
    }
}
