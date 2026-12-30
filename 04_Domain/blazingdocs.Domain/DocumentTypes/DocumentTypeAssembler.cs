using System;
using System.Collections.Generic;
using System.Linq;
using blazingdocs.Domain.Propertys;

namespace blazingdocs.Domain.DocumentTypes;

public static class DocumentTypeAssembler
{
    public static PropertyField ResolveDirectField(DocumentTypeId documentTypeId,
        PropertyFieldDefinition definition, PropertyFieldAssignment assignment)
    {
        return new(definition.PropertyFieldId, assignment.DisplayName ?? definition.PropertyFieldName,
            definition.PropertyType, assignment.IsRecommended, assignment.DisplayOrder, documentTypeId,
            IsInherited: false, HasOverride: false);
    }

    public static DocumentTypeDefinition[] ResolveDocumentTypes(
        IEnumerable<DocumentType> documentTypes, IEnumerable<PropertyFieldOverride> fieldOverrides)
    {
        Dictionary<DocumentTypeId, DocumentType> typesById = documentTypes.ToDictionary(type => type.DocumentTypeId);
        ILookup<DocumentTypeId, PropertyFieldOverride> overridesByType = fieldOverrides.ToLookup(field => field.DocumentTypeId);
        Dictionary<DocumentTypeId, DocumentTypeDefinition> resolvedTypes = new();
        HashSet<DocumentTypeId> visitingTypes = new();

        DocumentTypeDefinition ResolveDocumentType(DocumentTypeId documentTypeId)
        {
            if (resolvedTypes.TryGetValue(documentTypeId, out DocumentTypeDefinition? cachedType))
            {
                return cachedType;
            }

            if (!visitingTypes.Add(documentTypeId))
            {
                throw new InvalidOperationException("Zyklus in den Dokumentarten.");
            }

            DocumentType documentType = typesById[documentTypeId];
            DocumentTypeDefinition? parentType = documentType.ParentDocumentTypeId is { } parentId ? ResolveDocumentType(parentId) : null;
            Dictionary<PropertyFieldId, PropertyField> propertyFields = parentType?.PropertyFields.ToDictionary(
                field => field.PropertyFieldId, field => field with { IsInherited = true, HasOverride = false }) ?? [];
            foreach (PropertyFieldOverride fieldOverride in overridesByType[documentTypeId])
            {
                PropertyField field = propertyFields[fieldOverride.PropertyFieldId];
                propertyFields[field.PropertyFieldId] = field with
                {
                    HasOverride = true,
                    PropertyFieldName = fieldOverride.PropertyFieldName ?? field.PropertyFieldName,
                    IsRecommended = fieldOverride.IsRecommended ?? field.IsRecommended,
                    DisplayOrder = fieldOverride.DisplayOrder ?? field.DisplayOrder
                };
            }

            foreach (PropertyField field in documentType.PropertyFields)
            {
                propertyFields.Add(field.PropertyFieldId, field);
            }

            visitingTypes.Remove(documentTypeId);
            return resolvedTypes[documentTypeId] = new(
                documentTypeId, documentType.DocumentTypeName, documentType.ParentDocumentTypeId,
                parentType is null ? [] : [..parentType.AncestorDocumentTypeIds, parentType.DocumentTypeId],
                propertyFields.Values.OrderBy(field => field.DisplayOrder.Value)
                    .ThenBy(field => field.PropertyFieldId.Value).ToArray());
        }

        return typesById.Keys.OrderBy(documentTypeId => documentTypeId.Value).Select(ResolveDocumentType).ToArray();
    }
}
