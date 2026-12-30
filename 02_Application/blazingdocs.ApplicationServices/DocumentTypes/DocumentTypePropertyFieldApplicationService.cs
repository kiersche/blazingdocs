using System.Threading;
using System.Threading.Tasks;
using blazingdocs.Domain.DocumentTypes;
using blazingdocs.Domain.Propertys;
using blazingdocs.Domain;

namespace blazingdocs.ApplicationServices.DocumentTypes;

internal sealed class DocumentTypePropertyFieldApplicationService(IDocumentTypePropertyFieldRepository documentTypePropertyFieldRepository)
    : IDocumentTypePropertyFieldApplicationService
{
    public Task<PropertyFieldAssignment[]> GetPropertyFieldAssignmentsAsync(DocumentTypeId documentTypeId, CancellationToken cancellationToken)
    {
        return documentTypePropertyFieldRepository.GetPropertyFieldAssignmentsAsync(documentTypeId, cancellationToken);
    }

    public Task<PropertyFieldAssignment> GetPropertyFieldAssignmentAsync(DocumentTypeId documentTypeId, PropertyFieldId propertyFieldId, CancellationToken cancellationToken)
    {
        return documentTypePropertyFieldRepository.GetPropertyFieldAssignmentAsync(documentTypeId, propertyFieldId, cancellationToken);
    }

    public Task<PropertyFieldAssignment> CreatePropertyFieldAssignmentAsync(DocumentTypeId documentTypeId, PropertyFieldAssignment assignment, CancellationToken cancellationToken)
    {
        return documentTypePropertyFieldRepository.CreatePropertyFieldAssignmentAsync(documentTypeId, assignment, cancellationToken);
    }

    public Task<PropertyFieldAssignment> UpdatePropertyFieldAssignmentAsync(DocumentTypeId documentTypeId, PropertyFieldAssignment assignment, CancellationToken cancellationToken)
    {
        return documentTypePropertyFieldRepository.UpdatePropertyFieldAssignmentAsync(documentTypeId, assignment, cancellationToken);
    }

    public Task DeletePropertyFieldAssignmentAsync(DocumentTypeId documentTypeId, PropertyFieldId propertyFieldId, CancellationToken cancellationToken)
    {
        return documentTypePropertyFieldRepository.DeletePropertyFieldAssignmentAsync(documentTypeId, propertyFieldId, cancellationToken);
    }

    public Task<PropertyFieldOverride[]> GetPropertyFieldOverridesAsync(DocumentTypeId documentTypeId, CancellationToken cancellationToken)
    {
        return documentTypePropertyFieldRepository.GetPropertyFieldOverridesAsync(documentTypeId, cancellationToken);
    }

    public Task CreatePropertyFieldOverrideAsync(DocumentTypeId documentTypeId, PropertyFieldOverride fieldOverride, CancellationToken cancellationToken)
    {
        return documentTypePropertyFieldRepository.CreatePropertyFieldOverrideAsync(documentTypeId, fieldOverride, cancellationToken);
    }

    public Task UpdatePropertyFieldOverrideAsync(DocumentTypeId documentTypeId, PropertyFieldOverride fieldOverride, CancellationToken cancellationToken)
    {
        return documentTypePropertyFieldRepository.UpdatePropertyFieldOverrideAsync(documentTypeId, fieldOverride, cancellationToken);
    }

    public Task DeletePropertyFieldOverrideAsync(DocumentTypeId documentTypeId, PropertyFieldId propertyFieldId, CancellationToken cancellationToken)
    {
        return documentTypePropertyFieldRepository.DeletePropertyFieldOverrideAsync(documentTypeId, propertyFieldId, cancellationToken);
    }
}
