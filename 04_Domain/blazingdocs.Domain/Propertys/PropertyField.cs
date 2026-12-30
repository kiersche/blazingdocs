using blazingdocs.Domain.DocumentTypes;

namespace blazingdocs.Domain.Propertys;

public record PropertyField(
    PropertyFieldId PropertyFieldId,
    PropertyFieldName PropertyFieldName,
    PropertyType PropertyType,
    PropertyFieldRecommendation IsRecommended,
    PropertyFieldDisplayOrder DisplayOrder,
    DocumentTypeId SourceDocumentTypeId,
    bool IsInherited,
    bool HasOverride);
