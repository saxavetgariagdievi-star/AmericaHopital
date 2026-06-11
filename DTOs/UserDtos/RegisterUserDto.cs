using System.ComponentModel.DataAnnotations;
using MedicalServicePlatform.Modules.USRol;

namespace MedicalServicePlatform.DTOs.UserDtos
{
    public class RegisterUserDto
    {
        [Required(ErrorMessage = "UserName is required")]
        public string UserName { get; set; } = string.Empty;
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = string.Empty;
        [Required(ErrorMessage = "Password is required")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
        public string Password { get; set; } = string.Empty;
        public UserRole Role { get; set; }
    }
}