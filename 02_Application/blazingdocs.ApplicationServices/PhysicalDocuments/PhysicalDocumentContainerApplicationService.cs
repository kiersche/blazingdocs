using System.Threading;
using System.Threading.Tasks;
using blazingdocs.Domain;
using blazingdocs.Domain.PhysicalDocuments;

namespace blazingdocs.ApplicationServices.PhysicalDocuments;

internal sealed class PhysicalDocumentContainerApplicationService(IPhysicalDocumentContainerRepository physicalDocumentContainerRepository)
    : IPhysicalDocumentContainerApplicationService
{
    public Task<PhysicalDocumentContainer[]> GetPhysicalDocumentContainersAsync(CancellationToken cancellationToken)
    {
        return physicalDocumentContainerRepository.GetPhysicalDocumentContainersAsync(cancellationToken);
    }

    public Task<PhysicalDocumentContainer> GetPhysicalDocumentContainerAsync(PhysicalDocumentContainerId physicalDocumentContainerId, CancellationToken cancellationToken)
    {
        return physicalDocumentContainerRepository.GetPhysicalDocumentContainerAsync(physicalDocumentContainerId, cancellationToken);
    }

    public Task<PhysicalDocumentContainer> CreatePhysicalDocumentContainerAsync(PhysicalDocumentContainer physicalDocumentContainer, CancellationToken cancellationToken)
    {
        return physicalDocumentContainerRepository.CreatePhysicalDocumentContainerAsync(physicalDocumentContainer, cancellationToken);
    }

    public Task<PhysicalDocumentContainer> UpdatePhysicalDocumentContainerAsync(PhysicalDocumentContainer physicalDocumentContainer, CancellationToken cancellationToken)
    {
        return physicalDocumentContainerRepository.UpdatePhysicalDocumentContainerAsync(physicalDocumentContainer, cancellationToken);
    }

    public Task DeletePhysicalDocumentContainerAsync(PhysicalDocumentContainerId physicalDocumentContainerId, CancellationToken cancellationToken)
    {
        return physicalDocumentContainerRepository.DeletePhysicalDocumentContainerAsync(physicalDocumentContainerId, cancellationToken);
    }
}
