namespace blazingdocs.core.Model
{
    public class Property
    {
        public int PropertyId { get; set; }

        public int PropertyFieldId { get; set; }
        public PropertyField PropertyField { get; set; } = null!;

        public int? PropertyValueId { get; set; }
        public PropertyValue? PropertyValue { get; set; }

        public int DocumentId { get; set; }
        public Document Document { get; set; } = null!;
    }
}
