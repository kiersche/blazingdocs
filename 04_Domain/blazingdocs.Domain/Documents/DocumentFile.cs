using System;
using System.IO;

namespace blazingdocs.Domain.Documents;

public record DocumentFile(OriginalFilename OriginalFilename, Stream FileContent)
{
    public static int HeaderLength => "%PDF-"u8.Length;

    public static void ValidateFileHeader(OriginalFilename originalFilename, ReadOnlySpan<byte> fileHeader)
    {
        if (string.IsNullOrWhiteSpace(originalFilename.Value) || originalFilename.Value.Contains('\0'))
        {
            throw new DocumentValidationException("Ungültiger Dateiname.");
        }

        if (fileHeader.IsEmpty)
        {
            throw new DocumentValidationException("Die Datei ist leer.");
        }

        if (originalFilename.Value.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase)
            && !fileHeader.StartsWith("%PDF-"u8))
        {
            throw new DocumentValidationException("Die Datei hat keinen PDF-Kopf.");
        }
    }
}
