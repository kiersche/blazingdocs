using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using blazingdocs.Domain;
using blazingdocs.Domain.PhysicalDocuments;
using blazingdocs.core.Model;
using Microsoft.EntityFrameworkCore;
using DomainPhysicalDocumentContainer = blazingdocs.Domain.PhysicalDocuments.PhysicalDocumentContainer;

namespace blazingdocs.Repositories;

internal sealed class PhysicalDocumentContainerRepository(IDmsDbContext dbContext) : IPhysicalDocumentContainerRepository
{
    public async Task<DomainPhysicalDocumentContainer[]> GetPhysicalDocumentContainersAsync(CancellationToken cancellationToken)
    {
        return await dbContext.PhysicalDocumentContainers.AsNoTracking()
            .OrderBy(item => item.PhysicalDocumentContainerName).ThenBy(item => item.PhysicalDocumentContainerId)
            .Select(item => item.ToDomain()).ToArrayAsync(cancellationToken);
    }

    public async Task<DomainPhysicalDocumentContainer> GetPhysicalDocumentContainerAsync(PhysicalDocumentContainerId physicalDocumentContainerId, CancellationToken cancellationToken)
    {
        return (await dbContext.PhysicalDocumentContainers.FindAsync([physicalDocumentContainerId.Value], cancellationToken))?.ToDomain()
            ?? throw new CatalogEntryNotFoundException();
    }

    public async Task<DomainPhysicalDocumentContainer> CreatePhysicalDocumentContainerAsync(DomainPhysicalDocumentContainer physicalDocumentContainer, CancellationToken cancellationToken)
    {
        core.Model.PhysicalDocumentContainer created = await CatalogTransaction.ExecuteChangeAsync(dbContext, async () =>
        {
            DomainPhysicalDocumentContainer[] containers = await GetPhysicalDocumentContainersAsync(cancellationToken);
            CatalogRules.ValidateParent(physicalDocumentContainer.PhysicalDocumentContainerId,
                physicalDocumentContainer.ParentPhysicalDocumentContainerId,
                containers.ToDictionary(item => item.PhysicalDocumentContainerId, item => item.ParentPhysicalDocumentContainerId));
            core.Model.PhysicalDocumentContainer entity = core.Model.PhysicalDocumentContainer.FromDomain(physicalDocumentContainer);
            await dbContext.PhysicalDocumentContainers.AddAsync(entity, cancellationToken);
            return entity;
        }, cancellationToken);
        return created.ToDomain();
    }

    public async Task<DomainPhysicalDocumentContainer> UpdatePhysicalDocumentContainerAsync(DomainPhysicalDocumentContainer physicalDocumentContainer, CancellationToken cancellationToken)
    {
        PhysicalDocumentContainerId physicalDocumentContainerId = physicalDocumentContainer.PhysicalDocumentContainerId;
        core.Model.PhysicalDocumentContainer updated = await CatalogTransaction.ExecuteChangeAsync(dbContext, async () =>
        {
            core.Model.PhysicalDocumentContainer entity = await dbContext.PhysicalDocumentContainers.FindAsync([physicalDocumentContainerId.Value], cancellationToken)
                ?? throw new CatalogEntryNotFoundException();
            DomainPhysicalDocumentContainer[] containers = await GetPhysicalDocumentContainersAsync(cancellationToken);
            CatalogRules.ValidateParent(physicalDocumentContainer.PhysicalDocumentContainerId,
                physicalDocumentContainer.ParentPhysicalDocumentContainerId,
                containers.ToDictionary(item => item.PhysicalDocumentContainerId, item => item.ParentPhysicalDocumentContainerId));
            entity.Icon = physicalDocumentContainer.Icon?.Value ?? entity.Icon;
            entity.PhysicalDocumentContainerName = physicalDocumentContainer.PhysicalDocumentContainerName.Value;
            entity.ParentPhysicalDocumentContainerId = physicalDocumentContainer.ParentPhysicalDocumentContainerId?.Value;
            return entity;
        }, cancellationToken);
        return updated.ToDomain();
    }

    public async Task DeletePhysicalDocumentContainerAsync(PhysicalDocumentContainerId physicalDocumentContainerId, CancellationToken cancellationToken)
    {
        await CatalogTransaction.ExecuteChangeAsync(dbContext, async () =>
        {
            core.Model.PhysicalDocumentContainer entity = await dbContext.PhysicalDocumentContainers.FindAsync([physicalDocumentContainerId.Value], cancellationToken)
                ?? throw new CatalogEntryNotFoundException();
            CatalogRules.EnsureUnused(await dbContext.PhysicalDocumentContainers.AnyAsync(item =>
                item.PhysicalDocumentContainerId == physicalDocumentContainerId.Value &&
                (item.Children.Any() || item.PhysicalDocuments.Any()), cancellationToken));
            return dbContext.PhysicalDocumentContainers.Remove(entity);
        }, cancellationToken);
    }
}
