using System.Collections.Generic;
using System.Linq;
using blazingdocs.Domain.Propertys;

namespace blazingdocs.Contracts.DocumentTypes;

public sealed class DeleteUnusedFieldsRequestContract
{
    public required Dictionary<int, PropertyFieldRequestContract> Fields { get; init; }

    public PropertyFieldDefinition[] ToDomain()
    {
        if (Fields.Count == 0 || Fields.ContainsValue(null!))
        {
            throw new Domain.Documents.DocumentValidationException("Bitte die zu löschenden Felder angeben.");
        }

        return Fields.Select(pair => pair.Value.ToDomain(pair.Key)).ToArray();
    }

    public static DeleteUnusedFieldsRequestContract FromDomain(PropertyFieldDefinition[] fields)
    {
        return new()
        {
            Fields = fields.ToDictionary(field => field.PropertyFieldId.Value, PropertyFieldRequestContract.FromDomain)
        };
    }
}
