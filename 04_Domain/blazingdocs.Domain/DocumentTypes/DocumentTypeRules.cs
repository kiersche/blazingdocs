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

        if (next.Any(field => HasDirectAssignmentInBranch(documentType.DocumentTypeId, field.PropertyFieldId, types)))
        {
            throw new CatalogConflictException("Durch das Verschieben würde ein Feld doppelt zugeordnet.");
        }
    }

    public static void ValidateAssignment(DocumentTypeId documentTypeId, PropertyFieldId propertyFieldId,
        DocumentTypeDefinition[] types)
    {
        DocumentTypeDefinition current = types.SingleOrDefault(type => type.DocumentTypeId == documentTypeId)
            ?? throw new CatalogEntryNotFoundException();
        if (current.PropertyFields.Any(field => field.PropertyFieldId == propertyFieldId)
            || HasDirectAssignmentInBranch(documentTypeId, propertyFieldId, types))
        {
            throw new CatalogConflictException("Das Feld ist in diesem Vererbungszweig bereits zugeordnet.");
        }
    }

    private static bool HasDirectAssignmentInBranch(DocumentTypeId documentTypeId, PropertyFieldId propertyFieldId,
        DocumentTypeDefinition[] types)
    {
        return types.Any(type => (type.DocumentTypeId == documentTypeId || type.AncestorDocumentTypeIds.Contains(documentTypeId))
            && type.PropertyFields.Any(field => !field.IsInherited && field.PropertyFieldId == propertyFieldId));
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

    public static void EnsureFieldEditable(PropertyFieldId propertyFieldId)
    {
        if (propertyFieldId.IsProtected)
        {
            throw new DocumentValidationException("Die Felddefinitionen der Basis-Dokumentart sind geschützt.");
        }
    }

    public static void EnsureFieldNameAvailable(PropertyFieldName fieldName, bool alreadyUsed)
    {
        if (alreadyUsed)
        {
            throw new CatalogConflictException($"Ein Feld mit dem Namen „{fieldName.Value}“ existiert bereits.");
        }
    }

    public static void ValidateFieldType(PropertyType previousType, PropertyFieldDefinition field)
    {
        if (previousType != field.PropertyType)
        {
            throw new DocumentValidationException("Der Datentyp eines Feldes ist unveränderlich.");
        }
    }
}
