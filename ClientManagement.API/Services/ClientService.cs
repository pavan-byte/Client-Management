using ClientManagement.API.Models;
using ClientManagement.API.Repositories;

namespace ClientManagement.API.Services
{
    public class ClientService : IClientService
    {
        private readonly IClientRepository _repository;

        public ClientService(IClientRepository repository)
        {
            _repository = repository;
        }
        public async Task<List<Client>> GetClientsAsync(int page,int pageSize,string search)
        {
            return await _repository.GetPagedAsync(page, pageSize, search);
        }

        public async Task<Client> AddClientAsync(Client client)
        {
            await _repository.AddAsync(client);
            return client;
        }
    }
}