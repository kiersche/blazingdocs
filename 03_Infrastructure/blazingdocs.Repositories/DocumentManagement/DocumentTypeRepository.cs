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
            return entity;
        }, cancellationToken);
        documentTypes = null;
        return created.ToDomain();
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
            return entity;
        }, cancellationToken);
        documentTypes = null;
        return updated.ToDomain();
    }

    public async Task DeleteDocumentTypeAsync(DocumentTypeId documentTypeId, CancellationToken cancellationToken)
    {
        await CatalogTransaction.ExecuteChangeAsync(dbContext, async () =>
        {
            core.Model.DocumentType entity = await dbContext.DocumentTypes.FindAsync([documentTypeId.Value], cancellationToken)
                ?? throw new CatalogEntryNotFoundException();
            DocumentTypeRules.EnsureEditable(documentTypeId);
            CatalogRules.EnsureUnused(await dbContext.DocumentTypes.AnyAsync(item =>
                item.DocumentTypeId == documentTypeId.Value &&
                (item.Documents.Any() || item.Children.Any() || item.PropertyFields.Any()), cancellationToken));
            return dbContext.DocumentTypes.Remove(entity);
        }, cancellationToken);
        documentTypes = null;
    }
}
