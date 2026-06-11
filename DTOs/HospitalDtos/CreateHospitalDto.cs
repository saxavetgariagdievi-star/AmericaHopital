using System.ComponentModel.DataAnnotations;

namespace MedicalServicePlatform.DTOs.HospitalDtos
{
    public class CreateHospitalDto
    {
        [Required(ErrorMessage = "Hospital name is required")]
        [StringLength(150, ErrorMessage = "Hospital name cannot exceed 150 characters")]
        public string HospitalName { get; set; } = string.Empty;
        [Required(ErrorMessage = "Address is required")]
        [StringLength(250, ErrorMessage = "Address cannot exceed 250 characters")]
        public string Address { get; set; } = string.Empty;
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(150, ErrorMessage = "Email cannot exceed 150 characters")]
        public string Email { get; set; } = string.Empty;
    }
}