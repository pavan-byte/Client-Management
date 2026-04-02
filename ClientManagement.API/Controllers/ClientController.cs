using Microsoft.EntityFrameworkCore;
using ClientManagement.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ClientManagement.API.Services;

namespace ClientManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles =("Admin/Users"))]
    public class ClientController : ControllerBase
    {
        private readonly ClientService _service;

        public ClientController(ClientService service)
        {
            _service = service;
        }

        [HttpGet]

        public async Task<IActionResult> GetClients(
            int page=1,
            int pageSize=5,
            string search=""
            )
        {
            var clients = await _service.GetClientsAsync(page,pageSize,search);
            return Ok(clients);
        }

        [HttpPost]

        public async Task<IActionResult> AddClient([FromBody] Client client)
        {
            await _service.AddClientAsync(client);
            return Ok("client added successfully");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            return Ok();
        }
    }
}