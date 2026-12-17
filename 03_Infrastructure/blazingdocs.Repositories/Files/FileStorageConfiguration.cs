using System.IO;
using blazingdocs.Domain;

namespace blazingdocs.Repositories.Files;

public class FileStorageConfiguration
{
    public string StorageRootPath { get; set; } = string.Empty;

    internal string ResolveStoragePath(RelativePath relativePath)
    {
        // GetFullPath requires an absolute base. RelativePath allows only child segments.
        string targetFilePath = Path.GetFullPath(relativePath.Value, StorageRootPath);
        string currentPath = StorageRootPath;
        foreach (string segment in relativePath.Value.Split('/'))
        {
            currentPath = Path.Combine(currentPath, segment);
            FileAttributes attributes = new FileInfo(currentPath).Attributes;
            if (attributes != (FileAttributes)(-1) && attributes.HasFlag(FileAttributes.ReparsePoint))
            {
                throw new IOException($"Storage path contains a filesystem link: {currentPath}");
            }
        }

        return targetFilePath;
    }
}
