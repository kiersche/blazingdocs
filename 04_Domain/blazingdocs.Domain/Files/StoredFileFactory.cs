namespace blazingdocs.Domain;

public record StoredFileFactory(
    RelativePath RelativePath,
    OriginalFilename OriginalFilename,
    FileDescription? FileDescription)
{
    public StoredFile ToStoredFile(FileId fileId)
    {
        return new StoredFile(fileId, RelativePath, OriginalFilename, FileDescription);
    }
}
