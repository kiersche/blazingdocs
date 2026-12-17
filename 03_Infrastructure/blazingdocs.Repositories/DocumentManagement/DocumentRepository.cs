using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using blazingdocs.core.Model;
using blazingdocs.Domain;
using blazingdocs.Domain.Documents;
using blazingdocs.Domain.DocumentTypes;
using Microsoft.EntityFrameworkCore;
using DomainDocument = blazingdocs.Domain.Documents.Document;

namespace blazingdocs.Repositories;

internal sealed class DocumentRepository(IDmsDbContext dbContext, IDateTimeProvider dateTimeProvider)
    : IDocumentRepository
{
    private DocumentTypeDefinition[]? documentTypes;

    public async Task<DocumentTypeDefinition[]> GetDocumentTypesAsync(CancellationToken cancellationToken)
    {
        if (documentTypes is not null) return documentTypes;

        var typeEntities = await dbContext.DocumentTypes.AsNoTracking()
            .Include(documentType => documentType.PropertyFields).ToArrayAsync(cancellationToken);
        var fieldOverrides = await dbContext.PropertyFieldOverrides.AsNoTracking().ToArrayAsync(cancellationToken);
        return documentTypes = DocumentTypeAssembler.ResolveDocumentTypes(
            typeEntities.Select(documentType => documentType.ToDomain()),
            fieldOverrides.Select(fieldOverride => fieldOverride.ToDomain()));
    }

    public async Task<InboxItem[]> GetInboxItemsAsync(CancellationToken cancellationToken)
    {
        var documents = await dbContext.Documents.AsNoTracking()
            .Where(document => document.Files.Any())
            .OrderByDescending(document => document.DocumentCreatedTime).ThenByDescending(document => document.DocumentId)
            .Select(document => new InboxItemDto(
                document.DocumentId,
                document.DocumentTypeId ?? DocumentSchema.Root,
                document.Files.OrderBy(file => file.FileId).First().OriginalFilename,
                document.Properties.Where(property => property.PropertyFieldId == DocumentSchema.Title)
                    .Select(property => property.PropertyValue!.TextValue).FirstOrDefault(),
                document.DocumentCreatedTime,
                document.DocumentModifiedTime,
                document.DocumentReviewedTime)).ToArrayAsync(cancellationToken);

        return documents.Select(document => document.ToDomain()).ToArray();
    }

    public async Task<DocumentId> CreateDocumentAsync(OriginalFilename originalFilename, RelativePath relativePath,
        CancellationToken cancellationToken)
    {
        var document = DocumentAssembler.CreateDocument(new(relativePath, originalFilename, null),
            new(dateTimeProvider.Now.ToUniversalTime()));
        dbContext.Documents.Add(document);
        await dbContext.SaveChangesAsync(cancellationToken);
        return new(document.DocumentId);
    }

    public async Task<StoredFile> SaveFileAsync(StoredFileFactory storedFileFactory, CancellationToken cancellationToken)
    {
        var file = core.Model.File.FromDomain(storedFileFactory);
        dbContext.Files.Add(file);
        await dbContext.SaveChangesAsync(cancellationToken);
        return file.ToDomain();
    }

    public async Task<StoredFile?> GetDocumentFileAsync(DocumentId documentId, CancellationToken cancellationToken)
    {
        var storedFile = await dbContext.Files.AsNoTracking()
            .Where(file => file.DocumentId == documentId.Value)
            .OrderBy(file => file.FileId).FirstOrDefaultAsync(cancellationToken);
        return storedFile?.ToDomain();
    }

    public async Task<DomainDocument?> GetDocumentAsync(DocumentId documentId, CancellationToken cancellationToken)
    {
        var document = await dbContext.Documents.AsSplitQuery()
            .Include(item => item.Properties).ThenInclude(property => property.PropertyValue)
            .Include(item => item.Files)
            .Include(item => item.Categories)
            .Include(item => item.PhysicalDocument).ThenInclude(paper => paper!.PhysicalDocumentContainer)
            .SingleOrDefaultAsync(item => item.DocumentId == documentId.Value, cancellationToken);
        if (document is null) return null;

        var documentTypeId = document.DocumentTypeId ?? DocumentSchema.Root;
        var documentType = (await GetDocumentTypesAsync(cancellationToken))
            .Single(type => type.DocumentTypeId.Value == documentTypeId);
        return DocumentAssembler.ToDomain(document, documentType);
    }

    public async Task<DomainDocument> UpdateDocumentMetadataAsync(DomainDocument updatedDocument,
        DocumentModifiedTime expectedModifiedTime, CancellationToken cancellationToken)
    {
        var documentId = updatedDocument.DocumentId;
        var document = await dbContext.Documents.FindAsync([documentId.Value], cancellationToken);
        if (document is null || document.DocumentModifiedTime != expectedModifiedTime.Value)
            throw new DocumentConflictException(documentId);

        var propertyCollection = dbContext.Entry(document).Collection(item => item.Properties);
        if (!propertyCollection.IsLoaded)
            await propertyCollection.Query().Include(property => property.PropertyValue).LoadAsync(cancellationToken);
        var retainedFields = updatedDocument.Properties.Select(property => property.PropertyField.PropertyFieldId.Value)
            .ToHashSet();
        foreach (var property in document.Properties.Where(item => !retainedFields.Contains(item.PropertyFieldId)).ToList())
        {
            document.Properties.Remove(property);
            dbContext.Properties.Remove(property);
            if (property.PropertyValue is not null) dbContext.PropertyValues.Remove(property.PropertyValue);
        }

        DocumentAssembler.ApplyDocumentMetadata(document, updatedDocument);
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException conflict)
        {
            throw new DocumentConflictException(documentId, conflict);
        }
        return updatedDocument with
        {
            Properties = DocumentAssembler.ToDomainProperties(document.Properties, updatedDocument.DocumentType)
        };
    }
}
