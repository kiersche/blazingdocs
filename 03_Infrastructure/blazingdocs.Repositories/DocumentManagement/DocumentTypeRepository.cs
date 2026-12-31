using System.Linq;
using DomainDocumentType = blazingdocs.Domain.DocumentTypes.DocumentType;
using System.Threading;
using System.Threading.Tasks;
using blazingdocs.core.Model;
using blazingdocs.Domain;
using blazingdocs.Domain.DocumentTypes;
using Microsoft.EntityFrameworkCore;

namespace blazingdocs.Repositories;

internal sealed class DocumentTypeRepository(IDmsDbContext dbContext) : IDocumentTypeRepository
{
    private DocumentTypeDefinition[]? documentTypes;

    public async Task<DocumentTypeDefinition[]> GetDocumentTypesAsync(CancellationToken cancellationToken)
    {
        if (documentTypes is not null)
        {
            return documentTypes;
        }

        core.Model.DocumentType[] typeEntities = await dbContext.DocumentTypes.AsNoTracking()
            .Include(documentType => documentType.DocumentTypePropertyFields).ThenInclude(assignment => assignment.PropertyField)
            .ToArrayAsync(cancellationToken);
        PropertyFieldOverride[] fieldOverrides = await dbContext.PropertyFieldOverrides.AsNoTracking().ToArrayAsync(cancellationToken);
        return documentTypes = DocumentTypeAssembler.ResolveDocumentTypes(
            typeEntities.Select(documentType => documentType.ToDomain()),
            fieldOverrides.Select(fieldOverride => fieldOverride.ToDomain()));
    }

    public async Task<DocumentTypeDefinition> GetDocumentTypeAsync(DocumentTypeId documentTypeId, CancellationToken cancellationToken)
    {
        return (await GetDocumentTypesAsync(cancellationToken))
            .SingleOrDefault(item => item.DocumentTypeId == documentTypeId)
            ?? throw new CatalogEntryNotFoundException();
    }

    public async Task<DomainDocumentType> CreateDocumentTypeAsync(DomainDocumentType documentType, CancellationToken cancellationToken)
    {
        core.Model.DocumentType created = await CatalogTransaction.ExecuteChangeAsync(dbContext, async () =>
        {
            DocumentTypeDefinition[] types = await GetDocumentTypesAsync(cancellationToken);
            CatalogRules.ValidateParent(documentType.DocumentTypeId, documentType.ParentDocumentTypeId,
                types.ToDictionary(item => item.DocumentTypeId, item => item.ParentDocumentTypeId));
            core.Model.DocumentType entity = core.Model.DocumentType.FromDomain(documentType);
            await dbContext.DocumentTypes.AddAsync(entity, cancellationToken);
            if (documentType.Configuration is not null)
            {
                await dbContext.SaveChangesAsync(cancellationToken);
                await ReplaceConfigurationAsync(documentType, new(entity.DocumentTypeId), types, cancellationToken);
            }

            return entity;
        }, cancellationToken);
        documentTypes = null;
        return documentType with { DocumentTypeId = new(created.DocumentTypeId), Configuration = null };
    }

    public async Task<DomainDocumentType> UpdateDocumentTypeAsync(DomainDocumentType documentType, CancellationToken cancellationToken)
    {
        DocumentTypeId documentTypeId = documentType.DocumentTypeId;
        core.Model.DocumentType updated = await CatalogTransaction.ExecuteChangeAsync(dbContext, async () =>
        {
            core.Model.DocumentType entity = await dbContext.DocumentTypes.FindAsync([documentTypeId.Value], cancellationToken)
                ?? throw new CatalogEntryNotFoundException();
            DocumentTypeRules.EnsureEditable(documentTypeId);
            DocumentTypeDefinition[] types = await GetDocumentTypesAsync(cancellationToken);
            CatalogRules.ValidateParent(documentType.DocumentTypeId, documentType.ParentDocumentTypeId,
                types.ToDictionary(item => item.DocumentTypeId, item => item.ParentDocumentTypeId));
            DocumentTypeRules.ValidateMove(documentType, types);
            entity.DocumentTypeName = documentType.DocumentTypeName.Value;
            entity.ParentDocumentTypeId = documentType.ParentDocumentTypeId?.Value;
            if (documentType.Configuration is not null)
            {
                await ReplaceConfigurationAsync(documentType, documentTypeId, types, cancellationToken);
            }

            return entity;
        }, cancellationToken);
        documentTypes = null;
        return documentType with { DocumentTypeId = new(updated.DocumentTypeId), Configuration = null };
    }

    private async Task ReplaceConfigurationAsync(DomainDocumentType documentType, DocumentTypeId targetId,
        DocumentTypeDefinition[] types, CancellationToken cancellationToken)
    {
        DocumentTypeConfiguration configuration = documentType.Configuration!;
        DocumentTypeDefinition parent = types.Single(type => type.DocumentTypeId == documentType.ParentDocumentTypeId);
        configuration.ValidateConfiguration(documentType.DocumentTypeId, parent, types);
        int[] requestedIds = configuration.Assignments.Select(item => item.PropertyFieldId.Value).ToArray();
        if (await dbContext.PropertyFields.CountAsync(field => requestedIds.Contains(field.PropertyFieldId), cancellationToken)
            != requestedIds.Length)
        {
            throw new CatalogConflictException("Ein ausgewähltes Feld existiert nicht mehr.");
        }

        IQueryable<DocumentTypePropertyField> existing = dbContext.DocumentTypePropertyFields
            .Where(item => item.DocumentTypeId == targetId.Value);
        int[] removedIds = await existing.Select(item => item.PropertyFieldId)
            .Where(id => !requestedIds.Contains(id)).ToArrayAsync(cancellationToken);
        await DocumentTypePropertyFieldRepository.EnsureAssignmentsUnusedAsync(dbContext, targetId, removedIds, types, cancellationToken);
        await existing.ExecuteDeleteAsync(cancellationToken);
        await dbContext.PropertyFieldOverrides.Where(item => item.DocumentTypeId == targetId.Value)
            .ExecuteDeleteAsync(cancellationToken);
        foreach (Domain.Propertys.PropertyFieldAssignment assignment in configuration.Assignments)
        {
            dbContext.DocumentTypePropertyFields.Add(DocumentTypePropertyField.FromDomain(targetId, assignment));
        }

        foreach (NewPropertyField field in configuration.NewFields)
        {
            DocumentTypePropertyField assignment = DocumentTypePropertyField.FromDomain(targetId, field.Assignment);
            assignment.PropertyField = PropertyField.FromDomain(field.Definition);
            dbContext.DocumentTypePropertyFields.Add(assignment);
        }

        foreach (Domain.Propertys.PropertyFieldOverride fieldOverride in configuration.Overrides)
        {
            dbContext.PropertyFieldOverrides.Add(PropertyFieldOverride.FromDomain(fieldOverride with { DocumentTypeId = targetId }));
        }
    }

    public async Task DeleteDocumentTypeAsync(DocumentTypeId documentTypeId, CancellationToken cancellationToken)
    {
        await CatalogTransaction.ExecuteChangeAsync(dbContext, async () =>
        {
            core.Model.DocumentType entity = await dbContext.DocumentTypes.FindAsync([documentTypeId.Value], cancellationToken)
                ?? throw new CatalogEntryNotFoundException();
            DocumentTypeRules.EnsureEditable(documentTypeId);
            if (await dbContext.DocumentTypes.AnyAsync(item => item.DocumentTypeId == documentTypeId.Value &&
                (item.Documents.Any() || item.Children.Any()), cancellationToken))
            {
                throw new CatalogConflictException("Diese Dokumentart hat noch Dokumente oder Unterarten.");
            }

            await dbContext.DocumentTypePropertyFields.Where(item => item.DocumentTypeId == documentTypeId.Value)
                .ExecuteDeleteAsync(cancellationToken);
            await dbContext.PropertyFieldOverrides.Where(item => item.DocumentTypeId == documentTypeId.Value)
                .ExecuteDeleteAsync(cancellationToken);
            return dbContext.DocumentTypes.Remove(entity);
        }, cancellationToken);
        documentTypes = null;
    }
}
