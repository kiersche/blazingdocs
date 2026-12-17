using System.Text.Json.Serialization;

namespace blazingdocs.Contracts.Files;

public sealed class FileContract
{
    public required string OriginalFilename { get; init; }

    [JsonPropertyName("description")]
    public string? FileDescription { get; init; }

    public Domain.File ToDomain()
    {
        return new(
        new(OriginalFilename),
        FileDescription is null ? null : new(FileDescription));
    }

    public static FileContract FromDomain(Domain.File file)
    {
        return new()
        {
            OriginalFilename = file.OriginalFilename.Value,
            FileDescription = file.FileDescription?.Value
        };
    }
}
