using System.Linq;
using blazingdocs.Domain.Documents;
using blazingdocs.Domain.Propertys;

namespace blazingdocs.Domain.DocumentTypes;

public record DocumentTypeConfiguration(
    PropertyFieldAssignment[] Assignments,
    NewPropertyField[] NewFields,
    PropertyFieldOverride[] Overrides)
{
    public void ValidateConfiguration(DocumentTypeId documentTypeId, DocumentTypeDefinition parent,
        DocumentTypeDefinition[] types)
    {
        if (Assignments.DistinctBy(item => item.PropertyFieldId).Count() != Assignments.Length ||
            Overrides.DistinctBy(item => item.PropertyFieldId).Count() != Overrides.Length)
        {
            throw new DocumentValidationException("Jedes Feld darf nur einmal vorkommen.");
        }

        foreach (PropertyFieldAssignment assignment in Assignments)
        {
            if (parent.PropertyFields.Any(field => field.PropertyFieldId == assignment.PropertyFieldId) ||
                types.Any(type => type.AncestorDocumentTypeIds.Contains(documentTypeId) &&
                    type.PropertyFields.Any(field => !field.IsInherited && field.PropertyFieldId == assignment.PropertyFieldId)))
            {
                throw new CatalogConflictException("Das Feld ist in diesem Vererbungszweig bereits zugeordnet.");
            }
        }

        foreach (PropertyFieldOverride fieldOverride in Overrides)
        {
            DocumentTypeRules.ValidateOverride(documentTypeId, parent, fieldOverride);
        }
    }
}
