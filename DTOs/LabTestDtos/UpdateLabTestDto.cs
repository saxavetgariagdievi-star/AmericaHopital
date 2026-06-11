using System.ComponentModel.DataAnnotations;

namespace MedicalServicePlatform.DTOs.LabTestDtos
{
    public class UpdateLabTestDto
    {
        [StringLength(150, ErrorMessage = "Test name cannot exceed 150 characters")]
        public string? TestName { get; set; }
    }
}