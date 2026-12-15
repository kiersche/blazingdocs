using blazingdocs.Domain.Documents;
using System.Threading.Tasks;

namespace blazingdocs.Domain
{
    public interface IDocumentRepository
    {
        Task SaveDocumentAsync(Document document);

        Task SaveCategoryAsync(Category category);

        Task<StoredFile> SaveFileAsync(StoredFileFactory storedFileFactory);
    }
}
