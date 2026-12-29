using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using blazingdocs.Domain.DocumentTypes;
using blazingdocs.Domain.Propertys;
using blazingdocs.core.Model;
using blazingdocs.Domain;
using Microsoft.EntityFrameworkCore;
using DomainField = blazingdocs.Domain.Propertys.PropertyField;
using DomainOverride = blazingdocs.Domain.Propertys.PropertyFieldOverride;
using PropertyField = blazingdocs.core.Model.PropertyField;
using PropertyFieldOverride = blazingdocs.core.Model.PropertyFieldOverride;

namespace blazingdocs.Repositories;

internal sealed class PropertyFieldRepository(IDmsDbContext dbContext,
    IDocumentTypeRepository documentTypeRepository) : IPropertyFieldRepository
{
    public async Task<DomainField[]> GetPropertyFieldsAsync(DocumentTypeId documentTypeId, CancellationToken cancellationToken)
    {
        await documentTypeRepository.GetDocumentTypeAsync(documentTypeId, cancellationToken);
        return await dbContext.PropertyFields.AsNoTracking().Where(field => field.DocumentTypeId == documentTypeId.Value)
            .OrderBy(field => field.DisplayOrder).ThenBy(field => field.PropertyFieldId)
            .Select(field => field.ToDomain()).ToArrayAsync(cancellationToken);
    }

    public async Task<DomainField> GetPropertyFieldAsync(DocumentTypeId documentTypeId, PropertyFieldId propertyFieldId, CancellationToken cancellationToken)
    {
        return (await LoadPropertyFieldAsync(documentTypeId, propertyFieldId, cancellationToken)).ToDomain();
    }

    private async Task<PropertyField> LoadPropertyFieldAsync(DocumentTypeId documentTypeId,
        PropertyFieldId propertyFieldId, CancellationToken cancellationToken)
    {
        return await dbContext.PropertyFields.SingleOrDefaultAsync(field => field.DocumentTypeId == documentTypeId.Value
            && field.PropertyFieldId == propertyFieldId.Value, cancellationToken) ?? throw new CatalogEntryNotFoundException();
    }

    public async Task<DomainField> CreatePropertyFieldAsync(DocumentTypeId documentTypeId, DomainField propertyField, CancellationToken cancellationToken)
    {
        DocumentTypeRules.EnsureEditable(documentTypeId);
        PropertyField created = await CatalogTransaction.ExecuteChangeAsync(dbContext, async () =>
        {
            await documentTypeRepository.GetDocumentTypeAsync(documentTypeId, cancellationToken);
            PropertyField entity = PropertyField.FromDomain(propertyField, documentTypeId);
            dbContext.PropertyFields.Add(entity);
            return entity;
        }, cancellationToken);
        return created.ToDomain();
    }

    public async Task<DomainField> UpdatePropertyFieldAsync(DocumentTypeId documentTypeId, DomainField propertyField, CancellationToken cancellationToken)
    {
        DocumentTypeRules.EnsureEditable(documentTypeId);
        return await CatalogTransaction.ExecuteChangeAsync(dbContext, async () =>
        {
            PropertyField entity = await LoadPropertyFieldAsync(documentTypeId, propertyField.PropertyFieldId, cancellationToken);
            DocumentTypeRules.ValidateFieldType(entity.PropertyType, propertyField);
            entity.PropertyFieldName = propertyField.PropertyFieldName.Value;
            entity.DisplayOrder = propertyField.DisplayOrder.Value;
            entity.IsRecommended = propertyField.IsRecommended.Value;
            return entity.ToDomain();
        }, cancellationToken);
    }

    public Task DeletePropertyFieldAsync(DocumentTypeId documentTypeId, PropertyFieldId propertyFieldId, CancellationToken cancellationToken)
    {
        DocumentTypeRules.EnsureEditable(documentTypeId);
        return CatalogTransaction.ExecuteChangeAsync(dbContext, async () =>
        {
            PropertyField entity = await LoadPropertyFieldAsync(documentTypeId, propertyFieldId, cancellationToken);
            CatalogRules.EnsureUnused(await dbContext.Properties.AnyAsync(item => item.PropertyFieldId == propertyFieldId.Value, cancellationToken)
                || await dbContext.PropertyFieldOverrides.AnyAsync(item => item.PropertyFieldId == propertyFieldId.Value, cancellationToken));
            return dbContext.PropertyFields.Remove(entity);
        }, cancellationToken);
    }

    public async Task<DomainOverride[]> GetPropertyFieldOverridesAsync(DocumentTypeId documentTypeId, CancellationToken cancellationToken)
    {
        await documentTypeRepository.GetDocumentTypeAsync(documentTypeId, cancellationToken);
        return await dbContext.PropertyFieldOverrides.AsNoTracking()
            .Where(item => item.DocumentTypeId == documentTypeId.Value).OrderBy(item => item.PropertyFieldId)
            .Select(item => item.ToDomain()).ToArrayAsync(cancellationToken);
    }

    public Task CreatePropertyFieldOverrideAsync(DocumentTypeId documentTypeId, DomainOverride fieldOverride, CancellationToken cancellationToken)
    {
        DocumentTypeRules.EnsureEditable(documentTypeId);
        return CatalogTransaction.ExecuteChangeAsync(dbContext, async () =>
        {
            DocumentTypeDefinition type = await documentTypeRepository.GetDocumentTypeAsync(documentTypeId, cancellationToken);
            DocumentTypeDefinition parent = await documentTypeRepository.GetDocumentTypeAsync(type.ParentDocumentTypeId!, cancellationToken);
            DocumentTypeRules.ValidateOverride(documentTypeId, parent, fieldOverride);
            return dbContext.PropertyFieldOverrides.Add(PropertyFieldOverride.FromDomain(fieldOverride));
        }, cancellationToken);
    }

    public Task UpdatePropertyFieldOverrideAsync(DocumentTypeId documentTypeId, DomainOverride fieldOverride, CancellationToken cancellationToken)
    {
        DocumentTypeRules.EnsureEditable(documentTypeId);
        return CatalogTransaction.ExecuteChangeAsync(dbContext, async () =>
        {
            PropertyFieldOverride existing = await dbContext.PropertyFieldOverrides.FindAsync(
                [documentTypeId.Value, fieldOverride.PropertyFieldId.Value], cancellationToken)
                ?? throw new CatalogEntryNotFoundException();
            dbContext.Entry(existing).CurrentValues.SetValues(PropertyFieldOverride.FromDomain(fieldOverride));
            return existing;
        }, cancellationToken);
    }

    public Task DeletePropertyFieldOverrideAsync(DocumentTypeId documentTypeId, PropertyFieldId propertyFieldId, CancellationToken cancellationToken)
    {
        DocumentTypeRules.EnsureEditable(documentTypeId);
        return CatalogTransaction.ExecuteChangeAsync(dbContext, async () =>
        {
            PropertyFieldOverride entity = await dbContext.PropertyFieldOverrides.FindAsync(
                [documentTypeId.Value, propertyFieldId.Value], cancellationToken) ?? throw new CatalogEntryNotFoundException();
            return dbContext.PropertyFieldOverrides.Remove(entity);
        }, cancellationToken);
    }
}
