using blazingdocs.Domain.Propertys;

namespace blazingdocs.Domain.DocumentTypes;

public record DocumentType(
    DocumentTypeId DocumentTypeId,
    DocumentTypeName DocumentTypeName,
    DocumentTypeId? ParentDocumentTypeId,
    PropertyField[] PropertyFields,
    DocumentTypeConfiguration? Configuration = null);
