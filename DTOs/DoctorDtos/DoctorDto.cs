using System.ComponentModel.DataAnnotations;

namespace MedicalServicePlatform.DTOs.DoctorDtos
{
    public class DoctorDto
    {
        [Required(ErrorMessage = "Id is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Id")]
        public int Id { get; set; }

        [Required(ErrorMessage = "First name is required")]
        [StringLength(50, ErrorMessage = "First name cannot exceed 50 characters")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required")]
        [StringLength(50, ErrorMessage = "Last name cannot exceed 50 characters")]
        public string LastName { get; set; } = string.Empty;

        public string FullName => $"{FirstName} {LastName}".Trim();
        public string ImgUrl { get; set; } = string.Empty;

        [Required(ErrorMessage = "Specialization is required")]
        [StringLength(100, ErrorMessage = "Specialization cannot exceed 100 characters")]
        public string Specialization { get; set; } = string.Empty;

        [StringLength(2000, ErrorMessage = "Biography cannot exceed 2000 characters")]
        public string Biography { get; set; } = string.Empty;

        [Required(ErrorMessage = "DepartmentId is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid DepartmentId")]
        public int DepartmentId { get; set; }

        public string DepartmentName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = string.Empty;
    }
}