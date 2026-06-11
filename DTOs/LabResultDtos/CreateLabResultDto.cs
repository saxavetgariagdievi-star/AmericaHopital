using System.ComponentModel.DataAnnotations;

namespace MedicalServicePlatform.DTOs.LabResultDtos
{
    public class CreateLabResultDto
    {
        [Required]
        [StringLength(150)]
        public string Result { get; set; } = string.Empty;
        [Required]
        [StringLength(100)]
        public string Unit { get; set; } = string.Empty;
        [Required]
        [StringLength(50)]
        public string ReferenceRange { get; set; } = string.Empty;
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "LabTestId must be valid")]
        public int LabTestId { get; set; }
    }
}