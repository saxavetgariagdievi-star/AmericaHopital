using System.ComponentModel.DataAnnotations;
using MedicalServicePlatform.Modules.AP;
using MedicalServicePlatform.Modules.Base;
using MedicalServicePlatform.Modules.USRol;

namespace MedicalServicePlatform.Modules.Us
{
    public class User : BaseEntity
    {
        [Required(ErrorMessage = "Username is required")]
        [StringLength(50, ErrorMessage = "Username cannot exceed 50 characters")]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(150, ErrorMessage = "Email cannot exceed 150 characters")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password hash is required")]
        public string PasswordHash { get; set; } = string.Empty;

        [Required(ErrorMessage = "User role is required")]
        public UserRole Role { get; set; }

        public ICollection<Appointment>? Appointments { get; set; }

        public ICollection<RefreshToken> Tokens { get; set; } = new List<RefreshToken>();
    }
}