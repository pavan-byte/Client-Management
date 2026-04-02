using ClientManagement.API.Models;

namespace ClientManagement.API.Services
{
    public interface IUserService
    {
        Task<User> RegisterUserAsync(User user);

        Task<User> ValidateUserAsync(string username, string password);

        Task<string> LoginAsync(string username, string password);
    }
}