using ClientManagement.API.Data;
using ClientManagement.API.Repositories;
using Microsoft.AspNetCore.Http;
using ClientManagement.API.Models;

namespace ClientManagement.API.Services
{
    public class DocumentService : IDocumentService
    {
        private readonly IDocumentRepository _repository;
        private readonly IWebHostEnvironment _environment;

        public DocumentService(IDocumentRepository repository, IWebHostEnvironment environment)
        {
            _repository = repository;
            _environment = environment;
        }

        public async Task<string> UploadFileAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return null;
            }

            var uploadsfolder = Path.Combine(_environment.WebRootPath, "uploads");
            if (!Directory.Exists(uploadsfolder))
            {
                Directory.CreateDirectory(uploadsfolder);
            }
            var filename = Guid.NewGuid() + "_" + file.FileName;
            var filepath = Path.Combine(uploadsfolder, filename);

            using (var Stream=new FileStream(filepath, FileMode.Create))
            {
                await file.CopyToAsync(Stream);
            }
            var document = new Document
            {
                FileName = file.FileName,
                FilePath = "/uploads/" + filename
            };

            await _repository.AddAsync(document);
            return document.FilePath;
        }
    }
}