using System.Threading;
using System.Threading.Tasks;
using blazingdocs.Domain;
using blazingdocs.Domain.PhysicalDocuments;

namespace blazingdocs.ApplicationServices.PhysicalDocuments;

public interface IPhysicalDocumentContainerApplicationService
{
    Task<PhysicalDocumentContainer[]> GetPhysicalDocumentContainersAsync(CancellationToken cancellationToken);
    Task<PhysicalDocumentContainer> GetPhysicalDocumentContainerAsync(PhysicalDocumentContainerId physicalDocumentContainerId, CancellationToken cancellationToken);
    Task<PhysicalDocumentContainer> CreatePhysicalDocumentContainerAsync(PhysicalDocumentContainer physicalDocumentContainer, CancellationToken cancellationToken);
    Task<PhysicalDocumentContainer> UpdatePhysicalDocumentContainerAsync(PhysicalDocumentContainer physicalDocumentContainer, CancellationToken cancellationToken);
    Task DeletePhysicalDocumentContainerAsync(PhysicalDocumentContainerId physicalDocumentContainerId, CancellationToken cancellationToken);
}
