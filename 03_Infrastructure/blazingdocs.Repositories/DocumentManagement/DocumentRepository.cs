using blazingdocs.core.Model;
using blazingdocs.Domain;
using System;
using System.Threading.Tasks;
using File = blazingdocs.core.Model.File;

namespace blazingdocs.Repositories
{
    internal class DocumentRepository : IDocumentRepository
    {
        private readonly DmsDbContext dbContext;

        public DocumentRepository(DmsDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public Task SaveCategoryAsync(Domain.Category category)
        {
            throw new NotImplementedException();
        }

        public Task SaveDocumentAsync(Domain.Documents.Document document)
        {
            throw new NotImplementedException();
        }

        public async Task<StoredFile> SaveFileAsync(StoredFileFactory storedFileFactory)
        {
            File file = File.FromStoredFileFactory(storedFileFactory);
            await dbContext.AddAsync(file);
            await dbContext.SaveChangesAsync();
            return storedFileFactory.ToStoredFile(new FileId(file.FileId));
        }
    }
}
