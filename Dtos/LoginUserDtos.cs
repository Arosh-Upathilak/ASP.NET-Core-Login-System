using System.ComponentModel.DataAnnotations;

namespace CookieAuthApp.Dtos
{
    public class LoginUserDtos
    {
        [Required(ErrorMessage = "Email is required")]
        public string? Email { get; set; }
        [Required(ErrorMessage = "Password is required")]
        public string? Password { get; set; }

    }
}