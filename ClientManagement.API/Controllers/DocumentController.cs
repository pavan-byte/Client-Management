using ClientManagement.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace ClientManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class DocumentController : ControllerBase
    {
        private readonly IDocumentService _service;

        public DocumentController(IDocumentService service)
        {
            _service = service;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> UploadFile(IFormFile file)
        {
            var path = await _service.UploadFileAsync(file);
            if (path == null)
            {
                return BadRequest("Invalid entry");
            }
            return Ok(new { FilePath = path });

        }
    }
}