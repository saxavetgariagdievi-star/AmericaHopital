using System.ComponentModel.DataAnnotations;
using MedicalServicePlatform.DTOs.LabResultDtos;
using MedicalServicePlatform.Modules.Lab;

namespace MedicalServicePlatform.DTOs.LabTestDtos
{
    public class LabTestDto
    {
        public int Id { get; set; }
        [Required]
        [StringLength(150, ErrorMessage = "Test name cannot exceed 150 characters")]
        public string TestName { get; set; } = string.Empty;
        [StringLength(150)]
        public string? PatientName { get; set; }
        public List<LabResultDto> LabResults { get; set; } = new();
    }
}