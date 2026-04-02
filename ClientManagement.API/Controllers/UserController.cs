using Microsoft.AspNetCore.Mvc;
using ClientManagement.API.Models;
using ClientManagement.API.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;

namespace ClientManagement.API.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _service;
        public UserController(IUserService service)
        {
            _service = service;
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register(User user)
        {
            var createduser = await _service.RegisterUserAsync(user);
            return Ok(createduser);
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login(string username, string password)
        {
            var token = await _service.LoginAsync(username, password);
            if (token == null)
            {
                return Unauthorized("invalid credentials");
            }
            return Ok(new {Token = token});
        }
    }
}