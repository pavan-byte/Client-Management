using ClientManagement.API.Models;

namespace ClientManagement.API.Services
{
    public interface IJwtService
    {
        string GenerateToken(User user);
    }
}
