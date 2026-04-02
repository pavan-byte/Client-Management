using ClientManagement.API.Models;
using ClientManagement.API.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace ClientManagement.API.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repository;
        private readonly IJwtService _jwtservice;
        
        public UserService(IUserRepository repository,IJwtService jwtservice)
        {
            _repository = repository;
            _jwtservice = jwtservice;
        }

        public async Task<User> RegisterUserAsync(User user)
        {
            await _repository.AddUserAsync(user);
            return user;
        }

        public async Task<User> ValidateUserAsync(string Username, string password)
        {
            var user = await _repository.GetUserByUsernameAsync(Username);
            //fetching user from database using repository


            if (user == null)//check if user exists
            {
                return null;
            }

            if (user.Password != password)//check password
            {
                return null;
            }

            return user; //return valid user
        }

        public async Task<string> LoginAsync(string username,string password)
        {
            var user = await _repository.GetUserByUsernameAsync(username);

            if (user == null || user.Password != password)
            {
                return null;
            }
            return _jwtservice.GenerateToken(user);
        }

    }
}