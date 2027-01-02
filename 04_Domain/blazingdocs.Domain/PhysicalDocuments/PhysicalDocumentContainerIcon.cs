using blazingdocs.Domain.Documents;

namespace blazingdocs.Domain.PhysicalDocuments;

public sealed record PhysicalDocumentContainerIcon
{
    public const string Default = "box";
    public string Value { get; }

    public PhysicalDocumentContainerIcon(string value)
    {
        if (value is not ("house" or "room" or "cabinet" or "shelf" or "drawer" or "archive" or
            Default or "binder" or "folder" or "envelope" or "safe" or "briefcase"))
        {
            throw new DocumentValidationException("Unbekanntes Symbol für den Aufbewahrungsort.");
        }

        Value = value;
    }
}
