using System.ComponentModel.DataAnnotations; //imports validations
namespace ClientManagement.API.Models
{
    public class Client
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }
        public string Email { get; set; }
        public string Company { get; set; }
    }
}