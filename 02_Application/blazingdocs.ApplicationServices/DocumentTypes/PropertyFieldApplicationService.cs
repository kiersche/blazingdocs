using System.Threading;
using System.Threading.Tasks;
using blazingdocs.Domain.DocumentTypes;
using blazingdocs.Domain.Propertys;
using blazingdocs.Domain;

namespace blazingdocs.ApplicationServices.DocumentTypes;

internal sealed class PropertyFieldApplicationService(IPropertyFieldRepository propertyFieldRepository)
    : IPropertyFieldApplicationService
{
    public Task<PropertyFieldDefinition[]> GetPropertyFieldsAsync(CancellationToken cancellationToken)
    {
        return propertyFieldRepository.GetPropertyFieldsAsync(cancellationToken);
    }

    public Task<PropertyFieldDefinition> GetPropertyFieldAsync(PropertyFieldId propertyFieldId, CancellationToken cancellationToken)
    {
        return propertyFieldRepository.GetPropertyFieldAsync(propertyFieldId, cancellationToken);
    }

    public Task<PropertyFieldDefinition> CreatePropertyFieldAsync(PropertyFieldDefinition propertyField, CancellationToken cancellationToken)
    {
        return propertyFieldRepository.CreatePropertyFieldAsync(propertyField, cancellationToken);
    }

    public Task<PropertyFieldDefinition> UpdatePropertyFieldAsync(PropertyFieldDefinition propertyField, CancellationToken cancellationToken)
    {
        return propertyFieldRepository.UpdatePropertyFieldAsync(propertyField, cancellationToken);
    }

    public Task DeleteUnusedFieldsAsync(PropertyFieldDefinition[] fields, CancellationToken cancellationToken)
    {
        return propertyFieldRepository.DeleteUnusedFieldsAsync(fields, cancellationToken);
    }

    public Task DeletePropertyFieldAsync(PropertyFieldId propertyFieldId, CancellationToken cancellationToken)
    {
        return propertyFieldRepository.DeletePropertyFieldAsync(propertyFieldId, cancellationToken);
    }

    public Task<DocumentType[]> GetDocumentTypesForFieldAsync(PropertyFieldId propertyFieldId, CancellationToken cancellationToken)
    {
        return propertyFieldRepository.GetDocumentTypesForFieldAsync(propertyFieldId, cancellationToken);
    }
}
