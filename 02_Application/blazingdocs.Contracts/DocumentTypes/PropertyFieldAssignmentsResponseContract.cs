using System.Collections.Generic;
using System.Linq;
using blazingdocs.Domain.Propertys;

namespace blazingdocs.Contracts.DocumentTypes;

public sealed class PropertyFieldAssignmentsResponseContract : List<PropertyFieldAssignmentResponseContract>
{
    public PropertyFieldAssignment[] ToDomain()
    {
        return this.Select(item => item.ToDomain()).ToArray();
    }

    public static PropertyFieldAssignmentsResponseContract FromDomain(IEnumerable<PropertyFieldAssignment> fields)
    {
        return [.. fields.Select(PropertyFieldAssignmentResponseContract.FromDomain)];
    }
}
