using System.Threading;
using System.Threading.Tasks;
using blazingdocs.Domain.DocumentTypes;
using blazingdocs.Domain.Propertys;

namespace blazingdocs.ApplicationServices.DocumentTypes;

public interface IDocumentTypePropertyFieldApplicationService
{
    Task<PropertyFieldAssignment[]> GetPropertyFieldAssignmentsAsync(DocumentTypeId documentTypeId, CancellationToken cancellationToken);
    Task<PropertyFieldAssignment> GetPropertyFieldAssignmentAsync(DocumentTypeId documentTypeId, PropertyFieldId propertyFieldId, CancellationToken cancellationToken);
    Task<PropertyFieldAssignment> CreatePropertyFieldAssignmentAsync(DocumentTypeId documentTypeId, PropertyFieldAssignment assignment, CancellationToken cancellationToken);
    Task<PropertyFieldAssignment> UpdatePropertyFieldAssignmentAsync(DocumentTypeId documentTypeId, PropertyFieldAssignment assignment, CancellationToken cancellationToken);
    Task DeletePropertyFieldAssignmentAsync(DocumentTypeId documentTypeId, PropertyFieldId propertyFieldId, CancellationToken cancellationToken);
    Task<PropertyFieldOverride[]> GetPropertyFieldOverridesAsync(DocumentTypeId documentTypeId, CancellationToken cancellationToken);
    Task CreatePropertyFieldOverrideAsync(DocumentTypeId documentTypeId, PropertyFieldOverride fieldOverride, CancellationToken cancellationToken);
    Task UpdatePropertyFieldOverrideAsync(DocumentTypeId documentTypeId, PropertyFieldOverride fieldOverride, CancellationToken cancellationToken);
    Task DeletePropertyFieldOverrideAsync(DocumentTypeId documentTypeId, PropertyFieldId propertyFieldId, CancellationToken cancellationToken);
}
