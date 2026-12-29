using System.Linq;
using blazingdocs.Domain.Documents;
using blazingdocs.Domain.Propertys;

namespace blazingdocs.Domain.DocumentTypes;

public static class DocumentTypeRules
{
    public static void EnsureEditable(DocumentTypeId documentTypeId)
    {
        if (documentTypeId.Value == 1)
        {
            throw new DocumentValidationException("Die Basis-Dokumentart und ihre Felddefinitionen sind geschützt.");
        }
    }

    public static void ValidateMove(DocumentType documentType, DocumentTypeDefinition[] types)
    {
        DocumentTypeDefinition current = types.Single(item => item.DocumentTypeId == documentType.DocumentTypeId);
        if (current.ParentDocumentTypeId == documentType.ParentDocumentTypeId)
        {
            return;
        }

        PropertyField[] previous = types.Single(item => item.DocumentTypeId == current.ParentDocumentTypeId).PropertyFields;
        PropertyField[] next = types.Single(item => item.DocumentTypeId == documentType.ParentDocumentTypeId).PropertyFields;
        if (previous.Any(field => !next.Any(candidate => candidate.PropertyFieldId == field.PropertyFieldId)))
        {
            throw new CatalogConflictException("Durch das Verschieben würden geerbte Felder entfallen.");
        }
    }

    public static void ValidateOverride(DocumentTypeId documentTypeId, DocumentTypeDefinition parent,
        PropertyFieldOverride fieldOverride)
    {
        if (documentTypeId != fieldOverride.DocumentTypeId ||
            !parent.PropertyFields.Any(field => field.PropertyFieldId == fieldOverride.PropertyFieldId))
        {
            throw new DocumentValidationException("Nur geerbte Felder lassen sich überschreiben.");
        }
    }

    public static void ValidateFieldType(PropertyType previousType, PropertyField field)
    {
        if (previousType != field.PropertyType)
        {
            throw new DocumentValidationException("Der Datentyp eines Feldes ist unveränderlich.");
        }
    }
}
