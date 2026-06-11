using System.ComponentModel.DataAnnotations;

namespace MedicalServicePlatform.DTOs.LabTestDtos
{
    public class CreateLabTestDto
    {
        [Required]
        [StringLength(150, ErrorMessage = "Test name cannot exceed 150 characters")]
        public string TestName { get; set; } = string.Empty;
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "PatientId must be valid")]
        public int PatientId { get; set; }
    }
}