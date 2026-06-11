using System.ComponentModel.DataAnnotations;

namespace MedicalServicePlatform.DTOs.DoctorDtos
{
    public class UpdateDoctorDto
    {
        public string? ImgUrl { get; set; }

        [StringLength(50, ErrorMessage = "First name cannot exceed 50 characters")]
        public string? FirstName { get; set; }

        [StringLength(50, ErrorMessage = "Last name cannot exceed 50 characters")]
        public string? LastName { get; set; }

        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string? Email { get; set; }

        [StringLength(2000, ErrorMessage = "Biography cannot exceed 2000 characters")]
        public string? Biography { get; set; }

        [StringLength(100, ErrorMessage = "Specialization cannot exceed 100 characters")]
        public string? Specialization { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Invalid DepartmentId")]
        public int? DepartmentId { get; set; }
    }
}