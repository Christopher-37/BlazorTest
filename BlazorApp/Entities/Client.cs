using System.ComponentModel.DataAnnotations;

using System.ComponentModel.DataAnnotations;

namespace BlazorTest.Entities
{
    public class Client
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Required]
        [Phone]
        public string Phone { get; set; } = string.Empty;
    }
}
