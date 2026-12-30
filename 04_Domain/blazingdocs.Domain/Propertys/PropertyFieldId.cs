namespace blazingdocs.Domain.Propertys;

public record PropertyFieldId(int Value)
{
    public const int Title = 1;
    public const int DocumentDate = 2;
    public const int Notes = 3;

    public bool IsProtected => Value is Title or DocumentDate or Notes;
}
