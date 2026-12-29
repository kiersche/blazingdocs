using System.Threading;
using System.Threading.Tasks;
using blazingdocs.Domain.DocumentTypes;
using blazingdocs.Domain.Propertys;
using blazingdocs.Domain;

namespace blazingdocs.ApplicationServices.DocumentTypes;

internal sealed class PropertyFieldApplicationService(IPropertyFieldRepository propertyFieldRepository)
    : IPropertyFieldApplicationService
{
    public Task<PropertyField[]> GetPropertyFieldsAsync(DocumentTypeId documentTypeId, CancellationToken cancellationToken)
    {
        return propertyFieldRepository.GetPropertyFieldsAsync(documentTypeId, cancellationToken);
    }

    public Task<PropertyField> GetPropertyFieldAsync(DocumentTypeId documentTypeId, PropertyFieldId propertyFieldId, CancellationToken cancellationToken)
    {
        return propertyFieldRepository.GetPropertyFieldAsync(documentTypeId, propertyFieldId, cancellationToken);
    }

    public Task<PropertyField> CreatePropertyFieldAsync(DocumentTypeId documentTypeId, PropertyField propertyField, CancellationToken cancellationToken)
    {
        return propertyFieldRepository.CreatePropertyFieldAsync(documentTypeId, propertyField, cancellationToken);
    }

    public Task<PropertyField> UpdatePropertyFieldAsync(DocumentTypeId documentTypeId, PropertyField propertyField, CancellationToken cancellationToken)
    {
        return propertyFieldRepository.UpdatePropertyFieldAsync(documentTypeId, propertyField, cancellationToken);
    }

    public Task DeletePropertyFieldAsync(DocumentTypeId documentTypeId, PropertyFieldId propertyFieldId, CancellationToken cancellationToken)
    {
        return propertyFieldRepository.DeletePropertyFieldAsync(documentTypeId, propertyFieldId, cancellationToken);
    }

    public Task<PropertyFieldOverride[]> GetPropertyFieldOverridesAsync(DocumentTypeId documentTypeId, CancellationToken cancellationToken)
    {
        return propertyFieldRepository.GetPropertyFieldOverridesAsync(documentTypeId, cancellationToken);
    }

    public Task CreatePropertyFieldOverrideAsync(DocumentTypeId documentTypeId, PropertyFieldOverride fieldOverride, CancellationToken cancellationToken)
    {
        return propertyFieldRepository.CreatePropertyFieldOverrideAsync(documentTypeId, fieldOverride, cancellationToken);
    }

    public Task UpdatePropertyFieldOverrideAsync(DocumentTypeId documentTypeId, PropertyFieldOverride fieldOverride, CancellationToken cancellationToken)
    {
        return propertyFieldRepository.UpdatePropertyFieldOverrideAsync(documentTypeId, fieldOverride, cancellationToken);
    }

    public Task DeletePropertyFieldOverrideAsync(DocumentTypeId documentTypeId, PropertyFieldId propertyFieldId, CancellationToken cancellationToken)
    {
        return propertyFieldRepository.DeletePropertyFieldOverrideAsync(documentTypeId, propertyFieldId, cancellationToken);
    }
}
