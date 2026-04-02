using ClientManagement.API.Models;
namespace ClientManagement.API.Repositories
{
    public interface IClientRepository
    {
        Task<List<Client>> GetAllAsync();

        Task<List<Client>> GetPagedAsync(int page, int pageSize, string search);

        Task AddAsync(Client client);
    }

}