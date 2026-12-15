using blazingdocs.Domain.Documents;

namespace blazingdocs.Domain.Propertys
{
    public record Property(
        PropertyId PropertyId,
        PropertyField PropertyField,
        PropertyValue? PropertyValue,
        Document Document);
}
