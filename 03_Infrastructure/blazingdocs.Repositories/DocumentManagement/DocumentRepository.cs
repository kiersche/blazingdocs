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
    public Task<DocumentListItem[]> GetDocumentsAsync(CancellationToken cancellationToken)
    {
        return LoadDocumentListAsync(dbContext.Documents, null, cancellationToken);
    }

    public async Task<DocumentListItem[]> QueryDocumentsAsync(DocumentQuery query, CancellationToken cancellationToken)
    {
        IQueryable<core.Model.Document> documents = dbContext.Documents;
        if (query.TypeId is { } typeId)
        {
            DocumentTypeDefinition[] types = await documentTypeRepository.GetDocumentTypesAsync(cancellationToken);
            int[] typeIds = types.Where(type => type.DocumentTypeId == typeId || type.AncestorDocumentTypeIds.Contains(typeId))
                .Select(type => type.DocumentTypeId.Value).ToArray();
            documents = documents.Where(document => typeIds.Contains(document.DocumentTypeId ?? DocumentSchema.Root));
        }

        if (query.Reviewed is { } reviewed)
        {
            documents = documents.Where(document => document.DocumentReviewedTime.HasValue == reviewed.Value);
        }

        if (query.ContainerId is { } containerId)
        {
            documents = documents.Where(document => document.PhysicalDocument != null &&
                document.PhysicalDocument.PhysicalDocumentContainerId == containerId.Value);
        }

        if (query.CategoryIds.Length > 0)
        {
            int[] categoryIds = query.CategoryIds.Select(category => category.Value).ToArray();
            documents = documents.Where(document => document.Categories.Count(category =>
                categoryIds.Contains(category.CategoryId)) == categoryIds.Length);
        }

        if (query.DateFrom is { } dateFrom)
        {
            documents = documents.Where(document => document.Properties.Any(property =>
                property.PropertyFieldId == DocumentSchema.DocumentDate && property.PropertyValue!.DateValue >= dateFrom.Value));
        }

        if (query.DateTo is { } dateTo)
        {
            documents = documents.Where(document => document.Properties.Any(property =>
                property.PropertyFieldId == DocumentSchema.DocumentDate && property.PropertyValue!.DateValue <= dateTo.Value));
        }

        if (query.Text is { } text)
        {
            string pattern = "%" + text.Value.Replace("!", "!!").Replace("%", "!%").Replace("_", "!_") + "%";
            documents = documents.Where(document =>
                EF.Functions.ILike(document.DocumentType!.DocumentTypeName, pattern, "!") ||
                document.Files.Any(file => EF.Functions.ILike(file.OriginalFilename, pattern, "!")) ||
                document.Properties.Any(property => EF.Functions.ILike(property.PropertyValue!.TextValue!, pattern, "!")));
        }

        return await LoadDocumentListAsync(documents, query, cancellationToken);
    }

    private static Task<DocumentListItem[]> LoadDocumentListAsync(IQueryable<core.Model.Document> documents,
        DocumentQuery? query, CancellationToken cancellationToken)
    {
        documents = documents.AsNoTracking().Where(document => document.Files.Any())
            .OrderByDescending(document => document.DocumentCreatedTime).ThenByDescending(document => document.DocumentId);
        if (query is not null)
        {
            documents = documents.Skip(query.Offset).Take(query.Limit);
        }

        return documents.Select(document => DocumentListItemAssembler.ToDomain(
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
        if (document is null)
        {
            return null;
        }

        int documentTypeId = document.DocumentTypeId ?? DocumentSchema.Root;
        DocumentTypeDefinition documentType = (await documentTypeRepository.GetDocumentTypesAsync(cancellationToken))
            .Single(type => type.DocumentTypeId.Value == documentTypeId);
        return DocumentAssembler.ToDomain(document, documentType);
    }

    public async Task<DomainDocument> UpdateDocumentAsync(DomainDocument updatedDocument,
        DocumentModifiedTime expectedModifiedTime, DocumentMetadataUpdate? metadata, CancellationToken cancellationToken)
    {
        DocumentId documentId = updatedDocument.DocumentId;
        core.Model.Document? document = await dbContext.Documents.FindAsync([documentId.Value], cancellationToken);
        if (document is null || document.DocumentModifiedTime != expectedModifiedTime.Value)
        {
            throw new DocumentConflictException(documentId);
        }

        CollectionEntry<core.Model.Document, Property> propertyCollection = dbContext.Entry(document).Collection(item => item.Properties);
        if (!propertyCollection.IsLoaded)
        {
            await propertyCollection.Query().Include(property => property.PropertyValue).LoadAsync(cancellationToken);
        }

        HashSet<int> retainedFields = updatedDocument.Properties.Select(property => property.PropertyField.PropertyFieldId.Value)
            .ToHashSet();
        foreach (Property property in document.Properties.Where(item => !retainedFields.Contains(item.PropertyFieldId)).ToList())
        {
            document.Properties.Remove(property);
            dbContext.Properties.Remove(property);
            if (property.PropertyValue is not null)
            {
                dbContext.PropertyValues.Remove(property.PropertyValue);
            }
        }

        if (metadata?.CategoryIds is { } categoryIds)
        {
            int[] selectedIds = categoryIds.Select(categoryId => categoryId.Value).Distinct().ToArray();
            core.Model.Category[] categories = await dbContext.Categories
                .Where(category => selectedIds.Contains(category.CategoryId)).ToArrayAsync(cancellationToken);
            if (categories.Length != selectedIds.Length)
            {
                throw new DocumentValidationException("Unbekannte Kategorie.");
            }

            document.Categories = categories.ToList();
        }

        if (metadata?.Paper is { } location)
        {
            location.ValidateLocation();
            if (location.ContainerId is null)
            {
                document.PhysicalDocument = null;
            }
            else
            {
                core.Model.PhysicalDocumentContainer container = await dbContext.PhysicalDocumentContainers
                    .FindAsync([location.ContainerId.Value], cancellationToken)
                    ?? throw new DocumentValidationException("Unbekannter Ablageort.");
                document.PhysicalDocument ??= new();
                document.PhysicalDocument.PhysicalDocumentContainer = container;
                document.PhysicalDocument.IndexInContainer = location.Index?.Value;
            }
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
        catch (DbUpdateException exception) when (exception.InnerException is Npgsql.PostgresException
            { SqlState: Npgsql.PostgresErrorCodes.ForeignKeyViolation or Npgsql.PostgresErrorCodes.UniqueViolation
                or Npgsql.PostgresErrorCodes.DeadlockDetected })
        {
            throw new DocumentConflictException(documentId, exception);
        }

        return updatedDocument with
        {
            Categories = document.Categories.Select(category => category.ToDomain()).ToArray(),
            PhysicalDocument = document.PhysicalDocument?.ToDomain(),
            Properties = DocumentAssembler.ToDomainProperties(document.Properties, updatedDocument.DocumentType)
        };
    }
}
