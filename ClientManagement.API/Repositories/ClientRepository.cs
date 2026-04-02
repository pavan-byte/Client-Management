using Azure.Identity;
using ClientManagement.API.Data;
using ClientManagement.API.Models;
using Microsoft.EntityFrameworkCore;
namespace ClientManagement.API.Repositories
{
    public class ClientRepository : IClientRepository
    {
        private readonly ApplicationDbContext _context;

        public ClientRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Client>> GetAllAsync()
        {
            return await _context.Clients.ToListAsync();
        }
        public async Task AddAsync(Client client)
        {
            await _context.Clients.AddAsync(client);

            await _context.SaveChangesAsync();
        }

        public async Task<List<Client>> GetPagedAsync(int page, int pageSize, string search)
        {
            var query = _context.Clients.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(c => c.Name.Contains(search));
            }

            var skip = (page - 1) * pageSize;

            return await query
                .Skip(skip)
                .Take(pageSize)
                .ToListAsync();
        
        }
    }
}
