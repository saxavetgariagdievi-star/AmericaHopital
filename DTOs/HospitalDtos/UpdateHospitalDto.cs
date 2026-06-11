using System.ComponentModel.DataAnnotations;

namespace MedicalServicePlatform.DTOs.HospitalDtos
{
    public class UpdateHospitalDto
    {
        [StringLength(150, ErrorMessage = "Hospital name cannot exceed 150 characters")]
        public string? HospitalName { get; set; }

        [StringLength(250, ErrorMessage = "Address cannot exceed 250 characters")]
        public string? Address { get; set; }

        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(150, ErrorMessage = "Email cannot exceed 150 characters")]
        public string? Email { get; set; }
    }
}
