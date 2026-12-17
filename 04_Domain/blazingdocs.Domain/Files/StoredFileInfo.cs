namespace blazingdocs.Domain;

public record StoredFileInfo(FileId FileId, OriginalFilename OriginalFilename, FileDescription? FileDescription)
    : File(OriginalFilename, FileDescription);
