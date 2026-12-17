using System;
using System.Collections.Generic;
using System.Linq;
using blazingdocs.Domain.Propertys;

namespace blazingdocs.Domain.DocumentTypes;

public static class DocumentTypeAssembler
{
    public static DocumentTypeDefinition[] ResolveDocumentTypes(
        IEnumerable<DocumentType> documentTypes, IEnumerable<PropertyFieldOverride> fieldOverrides)
    {
        var typesById = documentTypes.ToDictionary(type => type.DocumentTypeId);
        var overridesByType = fieldOverrides.ToLookup(field => field.DocumentTypeId);
        var resolvedTypes = new Dictionary<DocumentTypeId, DocumentTypeDefinition>();
        var visitingTypes = new HashSet<DocumentTypeId>();

        DocumentTypeDefinition ResolveDocumentType(DocumentTypeId documentTypeId)
        {
            if (resolvedTypes.TryGetValue(documentTypeId, out var cachedType)) return cachedType;
            if (!visitingTypes.Add(documentTypeId)) throw new InvalidOperationException("Zyklus in den Dokumentarten.");

            var documentType = typesById[documentTypeId];
            var parentType = documentType.ParentDocumentTypeId is { } parentId ? ResolveDocumentType(parentId) : null;
            var propertyFields = parentType?.PropertyFields.ToDictionary(field => field.PropertyFieldId) ?? [];
            foreach (var fieldOverride in overridesByType[documentTypeId])
            {
                var field = propertyFields[fieldOverride.PropertyFieldId];
                propertyFields[field.PropertyFieldId] = field with
                {
                    PropertyFieldName = fieldOverride.PropertyFieldName ?? field.PropertyFieldName,
                    IsRecommended = fieldOverride.IsRecommended ?? field.IsRecommended,
                    DisplayOrder = fieldOverride.DisplayOrder ?? field.DisplayOrder
                };
            }

            foreach (var field in documentType.PropertyFields)
                propertyFields.Add(field.PropertyFieldId, field);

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
