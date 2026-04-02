using ClientManagement.API.Models;

namespace ClientManagement.API.Services
{
    public interface IClientService
    {
        Task<List<Client>> GetClientsAsync(int page, int pageSize, string search);
        Task<Client> AddClientAsync(Client client);
    }
}