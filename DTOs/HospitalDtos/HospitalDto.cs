using System.ComponentModel.DataAnnotations;

namespace MedicalServicePlatform.DTOs.HospitalDtos
{
    public class HospitalDto
    {
        [Required(ErrorMessage = "Id is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Id")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Hospital name is required")]
        [StringLength(150, ErrorMessage = "Hospital name cannot exceed 150 characters")]
        public string HospitalName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Address is required")]
        [StringLength(250, ErrorMessage = "Address cannot exceed 250 characters")]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(150, ErrorMessage = "Email cannot exceed 150 characters")]
        public string Email { get; set; } = string.Empty;
    }
}