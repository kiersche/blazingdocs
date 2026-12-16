namespace blazingdocs.core.Model
{
    public enum PropertyType { Text, Number, Float, Money, Date, DateTime }

    public class PropertyField
    {
        public int PropertyFieldId { get; set; }
        public int DocumentTypeId { get; set; }
        public bool IsRecommended { get; set; }
        public int DisplayOrder { get; set; }
        public string Name { get; set; } = null!;
        public PropertyType PropertyType { get; set; }
    }
}
