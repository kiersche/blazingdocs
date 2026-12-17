using blazingdocs.Domain.Propertys;

namespace blazingdocs.Domain.DocumentTypes;

public record DocumentTypeDefinition(
    DocumentTypeId DocumentTypeId,
    DocumentTypeName DocumentTypeName,
    DocumentTypeId? ParentDocumentTypeId,
    DocumentTypeId[] AncestorDocumentTypeIds,
    PropertyField[] PropertyFields);
