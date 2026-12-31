using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using blazingdocs.Domain.DocumentTypes;
using blazingdocs.Domain.Propertys;
using blazingdocs.core.Model;
using blazingdocs.Domain;
using Microsoft.EntityFrameworkCore;
using DomainOverride = blazingdocs.Domain.Propertys.PropertyFieldOverride;
using PropertyFieldOverride = blazingdocs.core.Model.PropertyFieldOverride;

namespace blazingdocs.Repositories;

internal sealed class DocumentTypePropertyFieldRepository(IDmsDbContext dbContext,
    IDocumentTypeRepository documentTypeRepository) : IDocumentTypePropertyFieldRepository
{
    public async Task<PropertyFieldAssignment[]> GetPropertyFieldAssignmentsAsync(DocumentTypeId documentTypeId,
        CancellationToken cancellationToken)
    {
        await documentTypeRepository.GetDocumentTypeAsync(documentTypeId, cancellationToken);
        return await dbContext.DocumentTypePropertyFields.AsNoTracking()
            .Where(item => item.DocumentTypeId == documentTypeId.Value)
            .OrderBy(item => item.DisplayOrder).ThenBy(item => item.PropertyFieldId)
            .Select(item => item.ToDomain()).ToArrayAsync(cancellationToken);
    }

    private async Task<DocumentTypePropertyField> LoadAssignmentAsync(DocumentTypeId documentTypeId,
        PropertyFieldId propertyFieldId, CancellationToken cancellationToken)
    {
        return await dbContext.DocumentTypePropertyFields.FindAsync([documentTypeId.Value, propertyFieldId.Value], cancellationToken)
            ?? throw new CatalogEntryNotFoundException();
    }

    public async Task<PropertyFieldAssignment> GetPropertyFieldAssignmentAsync(DocumentTypeId documentTypeId,
        PropertyFieldId propertyFieldId, CancellationToken cancellationToken)
    {
        return (await LoadAssignmentAsync(documentTypeId, propertyFieldId, cancellationToken)).ToDomain();
    }

    public Task<PropertyFieldAssignment> CreatePropertyFieldAssignmentAsync(DocumentTypeId documentTypeId,
        PropertyFieldAssignment assignment, CancellationToken cancellationToken)
    {
        DocumentTypeRules.EnsureEditable(documentTypeId);
        return CatalogTransaction.ExecuteChangeAsync(dbContext, async () =>
        {
            DocumentTypeRules.ValidateAssignment(documentTypeId, assignment.PropertyFieldId,
                await documentTypeRepository.GetDocumentTypesAsync(cancellationToken));
            if (!await dbContext.PropertyFields.AnyAsync(field => field.PropertyFieldId == assignment.PropertyFieldId.Value, cancellationToken))
            {
                throw new CatalogEntryNotFoundException();
            }

            dbContext.DocumentTypePropertyFields.Add(DocumentTypePropertyField.FromDomain(documentTypeId, assignment));
            return assignment;
        }, cancellationToken);
    }

    public Task<PropertyFieldAssignment> UpdatePropertyFieldAssignmentAsync(DocumentTypeId documentTypeId,
        PropertyFieldAssignment assignment, CancellationToken cancellationToken)
    {
        DocumentTypeRules.EnsureEditable(documentTypeId);
        return CatalogTransaction.ExecuteChangeAsync(dbContext, async () =>
        {
            DocumentTypePropertyField existing = await LoadAssignmentAsync(documentTypeId, assignment.PropertyFieldId, cancellationToken);
            dbContext.Entry(existing).CurrentValues.SetValues(DocumentTypePropertyField.FromDomain(documentTypeId, assignment));
            return assignment;
        }, cancellationToken);
    }

    public Task DeletePropertyFieldAssignmentAsync(DocumentTypeId documentTypeId, PropertyFieldId propertyFieldId,
        CancellationToken cancellationToken)
    {
        DocumentTypeRules.EnsureEditable(documentTypeId);
        return CatalogTransaction.ExecuteChangeAsync(dbContext, async () =>
        {
            DocumentTypePropertyField assignment = await LoadAssignmentAsync(documentTypeId, propertyFieldId, cancellationToken);
            await EnsureAssignmentsUnusedAsync(dbContext, documentTypeId, [propertyFieldId.Value],
                await documentTypeRepository.GetDocumentTypesAsync(cancellationToken), cancellationToken);
            return dbContext.DocumentTypePropertyFields.Remove(assignment);
        }, cancellationToken);
    }

    internal static async Task EnsureAssignmentsUnusedAsync(IDmsDbContext dbContext, DocumentTypeId documentTypeId,
        int[] fieldIds, DocumentTypeDefinition[] types, CancellationToken cancellationToken)
    {
        if (fieldIds.Length == 0)
        {
            return;
        }

        int[] affectedTypes = types.Where(type => type.DocumentTypeId == documentTypeId ||
            type.AncestorDocumentTypeIds.Contains(documentTypeId)).Select(type => type.DocumentTypeId.Value).ToArray();
        CatalogRules.EnsureUnused(await dbContext.PropertyFieldOverrides.AnyAsync(item =>
            fieldIds.Contains(item.PropertyFieldId) && affectedTypes.Contains(item.DocumentTypeId), cancellationToken)
            || await dbContext.Documents.AnyAsync(document => document.DocumentTypeId.HasValue
                && affectedTypes.Contains(document.DocumentTypeId.Value)
                && document.Properties.Any(item => fieldIds.Contains(item.PropertyFieldId)), cancellationToken));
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
