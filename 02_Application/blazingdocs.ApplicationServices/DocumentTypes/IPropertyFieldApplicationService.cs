using System.Threading;
using System.Threading.Tasks;
using blazingdocs.Domain.DocumentTypes;
using blazingdocs.Domain.Propertys;

namespace blazingdocs.ApplicationServices.DocumentTypes;

public interface IPropertyFieldApplicationService
{
    Task<PropertyFieldDefinition[]> GetPropertyFieldsAsync(CancellationToken cancellationToken);
    Task<PropertyFieldDefinition> GetPropertyFieldAsync(PropertyFieldId propertyFieldId, CancellationToken cancellationToken);
    Task<PropertyFieldDefinition> CreatePropertyFieldAsync(PropertyFieldDefinition propertyField, CancellationToken cancellationToken);
    Task<PropertyFieldDefinition> UpdatePropertyFieldAsync(PropertyFieldDefinition propertyField, CancellationToken cancellationToken);
    Task DeleteUnusedFieldsAsync(PropertyFieldDefinition[] fields, CancellationToken cancellationToken);
    Task DeletePropertyFieldAsync(PropertyFieldId propertyFieldId, CancellationToken cancellationToken);
    Task<DocumentType[]> GetDocumentTypesForFieldAsync(PropertyFieldId propertyFieldId, CancellationToken cancellationToken);
}
