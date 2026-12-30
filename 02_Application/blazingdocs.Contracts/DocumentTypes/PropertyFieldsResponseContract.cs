using System.Collections.Generic;
using System.Linq;
using blazingdocs.Domain.Propertys;

namespace blazingdocs.Contracts.DocumentTypes;

public sealed class PropertyFieldsResponseContract : List<PropertyFieldDefinitionResponseContract>
{
    public PropertyFieldDefinition[] ToDomain()
    {
        return this.Select(item => item.ToDomain()).ToArray();
    }

    public static PropertyFieldsResponseContract FromDomain(IEnumerable<PropertyFieldDefinition> fields)
    {
        return [.. fields.Select(PropertyFieldDefinitionResponseContract.FromDomain)];
    }
}
