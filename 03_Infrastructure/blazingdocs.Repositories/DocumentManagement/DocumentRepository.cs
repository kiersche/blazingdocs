using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using blazingdocs.core.Model;
using blazingdocs.Domain;
using blazingdocs.Domain.Documents;
using blazingdocs.Domain.DocumentTypes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using DomainDocument = blazingdocs.Domain.Documents.Document;

namespace blazingdocs.Repositories;

internal sealed class DocumentRepository(IDmsDbContext dbContext,
    IDocumentTypeRepository documentTypeRepository, IDateTimeProvider dateTimeProvider)
    : IDocumentRepository
{
    public async Task<DocumentListItem[]> GetDocumentsAsync(CancellationToken cancellationToken)
    {
        return await dbContext.Documents.AsNoTracking()
            .Where(document => document.Files.Any())
            .OrderByDescending(document => document.DocumentCreatedTime).ThenByDescending(document => document.DocumentId)
            .Select(document => DocumentListItemAssembler.ToDomain(
                document.DocumentId,
                document.DocumentTypeId ?? DocumentSchema.Root,
                document.Files.OrderBy(file => file.FileId).First().OriginalFilename,
                document.Properties.Where(property => property.PropertyFieldId == DocumentSchema.Title)
                    .Select(property => property.PropertyValue!.TextValue).FirstOrDefault(),
                document.DocumentCreatedTime,
                document.DocumentModifiedTime,
                document.DocumentReviewedTime)).ToArrayAsync(cancellationToken);
    }

    public async Task<DocumentId> CreateDocumentAsync(OriginalFilename originalFilename, RelativePath relativePath,
        CancellationToken cancellationToken)
    {
        core.Model.Document document = DocumentAssembler.CreateDocument(new(relativePath, originalFilename, null),
            new(dateTimeProvider.Now.ToUniversalTime()));
        dbContext.Documents.Add(document);
        await dbContext.SaveChangesAsync(cancellationToken);
        return new(document.DocumentId);
    }

    public async Task<StoredFile?> GetDocumentFileAsync(DocumentId documentId, CancellationToken cancellationToken)
    {
        core.Model.File? storedFile = await dbContext.Files.AsNoTracking()
            .Where(file => file.DocumentId == documentId.Value)
            .OrderBy(file => file.FileId).FirstOrDefaultAsync(cancellationToken);
        return storedFile?.ToDomain();
    }

    public async Task<DomainDocument?> GetDocumentAsync(DocumentId documentId, CancellationToken cancellationToken)
    {
        core.Model.Document? document = await dbContext.Documents.AsSplitQuery()
            .Include(item => item.Properties).ThenInclude(property => property.PropertyValue)
            .Include(item => item.Files)
            .Include(item => item.Categories)
            .Include(item => item.PhysicalDocument).ThenInclude(paper => paper!.PhysicalDocumentContainer)
            .SingleOrDefaultAsync(item => item.DocumentId == documentId.Value, cancellationToken);
        if (document is null) return null;

        int documentTypeId = document.DocumentTypeId ?? DocumentSchema.Root;
        DocumentTypeDefinition documentType = (await documentTypeRepository.GetDocumentTypesAsync(cancellationToken))
            .Single(type => type.DocumentTypeId.Value == documentTypeId);
        return DocumentAssembler.ToDomain(document, documentType);
    }

    public async Task<DomainDocument> UpdateDocumentAsync(DomainDocument updatedDocument,
        DocumentModifiedTime expectedModifiedTime, CancellationToken cancellationToken)
    {
        DocumentId documentId = updatedDocument.DocumentId;
        core.Model.Document? document = await dbContext.Documents.FindAsync([documentId.Value], cancellationToken);
        if (document is null || document.DocumentModifiedTime != expectedModifiedTime.Value)
            throw new DocumentConflictException(documentId);

        CollectionEntry<core.Model.Document, Property> propertyCollection = dbContext.Entry(document).Collection(item => item.Properties);
        if (!propertyCollection.IsLoaded)
            await propertyCollection.Query().Include(property => property.PropertyValue).LoadAsync(cancellationToken);
        HashSet<int> retainedFields = updatedDocument.Properties.Select(property => property.PropertyField.PropertyFieldId.Value)
            .ToHashSet();
        foreach (Property property in document.Properties.Where(item => !retainedFields.Contains(item.PropertyFieldId)).ToList())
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
