namespace blazingdocs.Domain.Propertys;

public record PropertyFieldAssignment(
    PropertyFieldId PropertyFieldId,
    PropertyFieldName? DisplayName,
    PropertyFieldRecommendation IsRecommended,
    PropertyFieldDisplayOrder DisplayOrder);
