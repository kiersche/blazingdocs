namespace blazingdocs.Domain;

public record StoredFile(
    FileId FileId,
    RelativePath RelativePath,
    OriginalFilename OriginalFilename,
    FileDescription? FileDescription) : StoredFileInfo(FileId, OriginalFilename, FileDescription);
