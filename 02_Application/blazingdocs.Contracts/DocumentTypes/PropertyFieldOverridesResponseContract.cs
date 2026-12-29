using System.Collections.Generic;
using System.Linq;
using blazingdocs.Domain.Propertys;

namespace blazingdocs.Contracts.DocumentTypes;

public sealed class PropertyFieldOverridesResponseContract : List<PropertyFieldOverrideResponseContract>
{
    public PropertyFieldOverride[] ToDomain(int documentTypeId)
    {
        return this.Select(item => item.ToDomain(documentTypeId)).ToArray();
    }

    public static PropertyFieldOverridesResponseContract FromDomain(IEnumerable<PropertyFieldOverride> fields)
    {
        return [.. fields.Select(PropertyFieldOverrideResponseContract.FromDomain)];
    }
}
