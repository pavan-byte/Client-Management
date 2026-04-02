using ClientManagement.API.Models;
namespace ClientManagement.API.Repositories
{
    public interface IDocumentRepository
    {
        Task AddAsync(Document document);
    }
        
}