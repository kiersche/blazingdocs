using System.Threading;
using System.Threading.Tasks;
using blazingdocs.Domain.DocumentTypes;
using blazingdocs.Domain.Propertys;

namespace blazingdocs.ApplicationServices.DocumentTypes;

public interface IPropertyFieldApplicationService
{
    Task<PropertyField[]> GetPropertyFieldsAsync(DocumentTypeId documentTypeId, CancellationToken cancellationToken);
    Task<PropertyField> GetPropertyFieldAsync(DocumentTypeId documentTypeId, PropertyFieldId propertyFieldId, CancellationToken cancellationToken);
    Task<PropertyField> CreatePropertyFieldAsync(DocumentTypeId documentTypeId, PropertyField propertyField, CancellationToken cancellationToken);
    Task<PropertyField> UpdatePropertyFieldAsync(DocumentTypeId documentTypeId, PropertyField propertyField, CancellationToken cancellationToken);
    Task DeletePropertyFieldAsync(DocumentTypeId documentTypeId, PropertyFieldId propertyFieldId, CancellationToken cancellationToken);
    Task<PropertyFieldOverride[]> GetPropertyFieldOverridesAsync(DocumentTypeId documentTypeId, CancellationToken cancellationToken);
    Task CreatePropertyFieldOverrideAsync(DocumentTypeId documentTypeId, PropertyFieldOverride fieldOverride, CancellationToken cancellationToken);
    Task UpdatePropertyFieldOverrideAsync(DocumentTypeId documentTypeId, PropertyFieldOverride fieldOverride, CancellationToken cancellationToken);
    Task DeletePropertyFieldOverrideAsync(DocumentTypeId documentTypeId, PropertyFieldId propertyFieldId, CancellationToken cancellationToken);
}
