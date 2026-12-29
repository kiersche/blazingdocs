using blazingdocs.Domain.DocumentTypes;
using blazingdocs.Domain.PhysicalDocuments;
using blazingdocs.Domain.Propertys;

namespace blazingdocs.Domain.Documents;

public record DocumentQuery(PropertyText? Text, DocumentTypeId? TypeId, CategoryId[] CategoryIds,
    PhysicalDocumentContainerId? ContainerId, IsDocumentReviewed? Reviewed, PropertyDate? DateFrom,
    PropertyDate? DateTo, int Offset, int Limit)
{
    public void ValidateQuery()
    {
        if (Offset < 0 || Limit is < 1 or > 500)
        {
            throw new DocumentValidationException("Offset muss mindestens 0 und Limit zwischen 1 und 500 sein.");
        }

        if (DateFrom?.Value > DateTo?.Value)
        {
            throw new DocumentValidationException("Der Datumsbereich ist ungültig.");
        }

        if (Text?.Value.Contains('\0') == true)
        {
            throw new DocumentValidationException("Ungültiger Suchtext.");
        }
    }
}
