using System.ComponentModel.DataAnnotations;
using MedicalServicePlatform.Modules.USRol;

namespace MedicalServicePlatform.DTOs.UserDtos
{
    public class UserDto
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "UserName is required")]
        public string UserName { get; set; } = string.Empty;
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = string.Empty;
    }
}