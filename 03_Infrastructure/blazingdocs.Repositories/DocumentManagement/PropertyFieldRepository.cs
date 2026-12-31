using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using blazingdocs.Domain;
using blazingdocs.Domain.DocumentTypes;
using blazingdocs.Domain.Propertys;
using Microsoft.EntityFrameworkCore;
using IDmsDbContext = blazingdocs.core.Model.IDmsDbContext;
using FieldEntity = blazingdocs.core.Model.PropertyField;

namespace blazingdocs.Repositories;

internal sealed class PropertyFieldRepository(IDmsDbContext dbContext) : IPropertyFieldRepository
{
    public async Task<PropertyFieldDefinition[]> GetPropertyFieldsAsync(CancellationToken cancellationToken)
    {
        return await dbContext.PropertyFields.AsNoTracking().OrderBy(field => field.PropertyFieldName)
            .Select(field => field.ToDomain()).ToArrayAsync(cancellationToken);
    }

    public async Task<DocumentType[]> GetDocumentTypesForFieldAsync(PropertyFieldId propertyFieldId, CancellationToken cancellationToken)
    {
        await GetPropertyFieldAsync(propertyFieldId, cancellationToken);
        return await dbContext.DocumentTypes.AsNoTracking()
            .Where(type => type.PropertyFields.Any(field => field.PropertyFieldId == propertyFieldId.Value))
            .OrderBy(type => type.DocumentTypeName).Select(type => type.ToDomain()).ToArrayAsync(cancellationToken);
    }

    private async Task<FieldEntity> LoadPropertyFieldAsync(PropertyFieldId propertyFieldId, CancellationToken cancellationToken)
    {
        return await dbContext.PropertyFields.FindAsync([propertyFieldId.Value], cancellationToken)
            ?? throw new CatalogEntryNotFoundException();
    }

    public async Task<PropertyFieldDefinition> GetPropertyFieldAsync(PropertyFieldId propertyFieldId, CancellationToken cancellationToken)
    {
        return (await LoadPropertyFieldAsync(propertyFieldId, cancellationToken)).ToDomain();
    }

    private async Task<FieldEntity> LoadEditableFieldAsync(PropertyFieldId propertyFieldId, CancellationToken cancellationToken)
    {
        DocumentTypeRules.EnsureFieldEditable(propertyFieldId);
        return await LoadPropertyFieldAsync(propertyFieldId, cancellationToken);
    }

    private async Task ValidateNameAsync(PropertyFieldDefinition field, CancellationToken cancellationToken)
    {
        string normalizedName = field.PropertyFieldName.Value.ToLowerInvariant();
        bool duplicate = await dbContext.PropertyFields.AnyAsync(item =>
            item.PropertyFieldId != field.PropertyFieldId.Value &&
            EF.Property<string>(item, "NormalizedName") == normalizedName, cancellationToken);
        DocumentTypeRules.EnsureFieldNameAvailable(field.PropertyFieldName, duplicate);
    }

    public async Task<PropertyFieldDefinition> CreatePropertyFieldAsync(PropertyFieldDefinition propertyField, CancellationToken cancellationToken)
    {
        FieldEntity created = await CatalogTransaction.ExecuteChangeAsync(dbContext, async () =>
        {
            await ValidateNameAsync(propertyField, cancellationToken);
            FieldEntity entity = FieldEntity.FromDomain(propertyField);
            dbContext.PropertyFields.Add(entity);
            return entity;
        }, cancellationToken);
        return created.ToDomain();
    }

    public Task<PropertyFieldDefinition> UpdatePropertyFieldAsync(PropertyFieldDefinition propertyField, CancellationToken cancellationToken)
    {
        return CatalogTransaction.ExecuteChangeAsync(dbContext, async () =>
        {
            FieldEntity entity = await LoadEditableFieldAsync(propertyField.PropertyFieldId, cancellationToken);
            DocumentTypeRules.ValidateFieldType(entity.PropertyType, propertyField);
            await ValidateNameAsync(propertyField, cancellationToken);
            entity.PropertyFieldName = propertyField.PropertyFieldName.Value;
            return entity.ToDomain();
        }, cancellationToken);
    }

    public Task DeleteUnusedFieldsAsync(PropertyFieldDefinition[] fields, CancellationToken cancellationToken)
    {
        return CatalogTransaction.ExecuteChangeAsync(dbContext, async () =>
        {
            int[] ids = fields.Select(field => field.PropertyFieldId.Value).ToArray();
            FieldEntity[] unused = await dbContext.PropertyFields.Where(field => ids.Contains(field.PropertyFieldId)
                && !field.DocumentTypes.Any()
                && !dbContext.Properties.Any(item => item.PropertyFieldId == field.PropertyFieldId)
                && !dbContext.PropertyFieldOverrides.Any(item => item.PropertyFieldId == field.PropertyFieldId))
                .ToArrayAsync(cancellationToken);
            if (unused.Length != fields.Length || unused.Select(field => field.ToDomain()).Except(fields).Any())
            {
                throw new CatalogConflictException("Die Felder wurden inzwischen geändert oder zugeordnet. Bitte neu laden.");
            }

            foreach (PropertyFieldDefinition field in fields)
            {
                DocumentTypeRules.EnsureFieldEditable(field.PropertyFieldId);
            }

            dbContext.PropertyFields.RemoveRange(unused);
            return unused.Length;
        }, cancellationToken);
    }

    public Task DeletePropertyFieldAsync(PropertyFieldId propertyFieldId, CancellationToken cancellationToken)
    {
        return CatalogTransaction.ExecuteChangeAsync(dbContext, async () =>
        {
            FieldEntity entity = await LoadEditableFieldAsync(propertyFieldId, cancellationToken);
            CatalogRules.EnsureUnused(await dbContext.DocumentTypePropertyFields.AnyAsync(item =>
                item.PropertyFieldId == propertyFieldId.Value, cancellationToken)
                || await dbContext.Properties.AnyAsync(item => item.PropertyFieldId == propertyFieldId.Value, cancellationToken)
                || await dbContext.PropertyFieldOverrides.AnyAsync(item => item.PropertyFieldId == propertyFieldId.Value, cancellationToken));
            return dbContext.PropertyFields.Remove(entity);
        }, cancellationToken);
    }
}
