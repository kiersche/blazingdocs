using blazingdocs.Domain.DocumentTypes;

namespace blazingdocs.Contracts.DocumentTypes;

public sealed class NewPropertyFieldContract
{
    public required PropertyFieldRequestContract Definition { get; init; }
    public required PropertyFieldAssignmentRequestContract Assignment { get; init; }

    public NewPropertyField ToDomain()
    {
        return new(Definition.ToDomain(), Assignment.ToDomain(0));
    }

    public static NewPropertyFieldContract FromDomain(NewPropertyField field)
    {
        return new()
        {
            Definition = PropertyFieldRequestContract.FromDomain(field.Definition),
            Assignment = PropertyFieldAssignmentRequestContract.FromDomain(field.Assignment)
        };
    }
}
