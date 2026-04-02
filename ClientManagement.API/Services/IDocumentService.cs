using ClientManagement.API.Models;
using Microsoft.AspNetCore.Http;

namespace ClientManagement.API.Services
{
    public interface IDocumentService
    {
        Task<string> UploadFileAsync(IFormFile file);
    }
}