using blazingdocs.Domain.DocumentTypes;

namespace blazingdocs.Domain.Propertys;

public record PropertyFieldOverride(
    DocumentTypeId DocumentTypeId,
    PropertyFieldId PropertyFieldId,
    PropertyFieldName? PropertyFieldName,
    PropertyFieldRecommendation? IsRecommended,
    PropertyFieldDisplayOrder? DisplayOrder);
