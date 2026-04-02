using Microsoft.EntityFrameworkCore;
using ClientManagement.API.Models;

namespace ClientManagement.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        public DbSet<Client> Clients { get; set; }
        public DbSet<User> Users { get; set; }

        public DbSet<Document> Documents { get; set; }
    }
}
