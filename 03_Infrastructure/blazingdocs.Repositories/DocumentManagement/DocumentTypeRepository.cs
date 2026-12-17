using System.Linq;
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
        if (documentTypes is not null) return documentTypes;

        core.Model.DocumentType[] typeEntities = await dbContext.DocumentTypes.AsNoTracking()
            .Include(documentType => documentType.PropertyFields).ToArrayAsync(cancellationToken);
        PropertyFieldOverride[] fieldOverrides = await dbContext.PropertyFieldOverrides.AsNoTracking().ToArrayAsync(cancellationToken);
        return documentTypes = DocumentTypeAssembler.ResolveDocumentTypes(
            typeEntities.Select(documentType => documentType.ToDomain()),
            fieldOverrides.Select(fieldOverride => fieldOverride.ToDomain()));
    }
}
