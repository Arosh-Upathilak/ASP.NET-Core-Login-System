using System.ComponentModel.DataAnnotations;

namespace CookieAuthApp.Models
{
    public class User
    {
        public int Id { get; set; }
        [Required]
        public required string Username { get; set; }
        [Required,EmailAddress]
        public required string Email { get; set; }
        [Required]
        public required string HashPassword { get; set; }
        public string ?Role { get; set; }
        
    }
}