using System.Collections.Generic;
using System.Linq;
using blazingdocs.Domain.DocumentTypes;
using blazingdocs.Domain.Documents;

namespace blazingdocs.Contracts.DocumentTypes;

public sealed class DocumentTypeConfigurationContract
{
    public required PropertyFieldAssignmentRequestContract[] Assignments { get; init; }
    public required NewPropertyFieldContract[] NewFields { get; init; }
    public required Dictionary<int, PropertyFieldOverrideRequestContract> Overrides { get; init; }

    public DocumentTypeConfiguration ToDomain(int documentTypeId)
    {
        if (Assignments.Contains(null) || NewFields.Contains(null) || Overrides.ContainsValue(null!))
        {
            throw new DocumentValidationException("Unvollständige Feldkonfiguration.");
        }

        return new(Assignments.Select(item => item.ToDomain()).ToArray(),
            NewFields.Select(item => item.ToDomain()).ToArray(),
            Overrides.Select(pair => pair.Value.ToDomain(documentTypeId, pair.Key)).ToArray());
    }

    public static DocumentTypeConfigurationContract FromDomain(DocumentTypeConfiguration configuration)
    {
        return new()
        {
            Assignments = configuration.Assignments.Select(PropertyFieldAssignmentRequestContract.FromDomain).ToArray(),
            NewFields = configuration.NewFields.Select(NewPropertyFieldContract.FromDomain).ToArray(),
            Overrides = configuration.Overrides.ToDictionary(item => item.PropertyFieldId.Value, PropertyFieldOverrideRequestContract.FromDomain)
        };
    }
}
