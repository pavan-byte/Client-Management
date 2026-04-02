using System.ComponentModel.DataAnnotations;

namespace ClientManagement.API.Models
{
    public class Document
    {
        [Key]
        public int Id { get; set; }

        public string FileName { get; set; }

        public string FilePath { get; set; }

        public int ClientId { get; set; }
    }
}