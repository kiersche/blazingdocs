using System.Collections.Generic;
using System.Linq;
using blazingdocs.Domain.Propertys;

namespace blazingdocs.Contracts.DocumentTypes;

public sealed class PropertyFieldsResponseContract : List<PropertyFieldResponseContract>
{
    public PropertyField[] ToDomain()
    {
        return this.Select(item => item.ToDomain()).ToArray();
    }

    public static PropertyFieldsResponseContract FromDomain(IEnumerable<PropertyField> fields)
    {
        return [.. fields.Select(PropertyFieldResponseContract.FromDomain)];
    }
}
