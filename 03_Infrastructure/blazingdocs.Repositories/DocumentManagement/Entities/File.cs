using System.ComponentModel.DataAnnotations.Schema;
using blazingdocs.Domain;

namespace blazingdocs.core.Model;

public class File
{
    public int FileId { get; set; }
    public string RelativePath { get; set; } = null!;
    [Column("Description")]
    public string? FileDescription { get; set; }
    public string OriginalFilename { get; set; } = null!;

    public int? DocumentId { get; set; }
    public Document? Document { get; set; }

    public static File FromDomain(StoredFileFactory storageCandidate)
    {
        return new File
        {
            RelativePath = storageCandidate.RelativePath.Value,
            FileDescription = storageCandidate.FileDescription?.Value,
            OriginalFilename = storageCandidate.OriginalFilename.Value
        };
    }

    public Domain.StoredFile ToDomain()
    {
        return new(
        new(FileId),
        new(RelativePath),
        new(OriginalFilename),
        FileDescription is { } fileDescription ? new(fileDescription) : null);
    }

    public static File FromDomain(Domain.StoredFile storedFile,
        Domain.Documents.DocumentId? documentId = null)
    {
        return new()
        {
            DocumentId = documentId?.Value,
            FileId = storedFile.FileId.Value,
            RelativePath = storedFile.RelativePath.Value,
            OriginalFilename = storedFile.OriginalFilename.Value,
            FileDescription = storedFile.FileDescription?.Value
        };
    }
}
