using System.ComponentModel.DataAnnotations;
using MedicalServicePlatform.Modules.GN;

namespace MedicalServicePlatform.DTOs.PatientDtos
{
    public class UpdatePatientDto
    {
        [StringLength(50, ErrorMessage = "First name cannot exceed 50 characters")]
        public string? FirstName { get; set; }

        [StringLength(50, ErrorMessage = "Last name cannot exceed 50 characters")]
        public string? LastName { get; set; }

        public string? ImgUrl { get; set; }

        public DateTime? BirthDate { get; set; }

        [Phone(ErrorMessage = "Invalid phone number")]
        [StringLength(20, ErrorMessage = "Phone cannot exceed 20 characters")]
        public string? Phone { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Invalid PersonNumber")]
        public int? PersonNumber { get; set; }

        public Gender? Gender { get; set; }
    }
}