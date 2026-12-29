using blazingdocs.Domain.PhysicalDocuments;

namespace blazingdocs.Domain.Documents;

public record PaperLocation(PhysicalDocumentContainerId? ContainerId, IndexInContainer? Index)
{
    public void ValidateLocation()
    {
        if (ContainerId is null && Index is not null)
        {
            throw new DocumentValidationException("Eine Position erfordert einen Ablageort.");
        }
    }
}
