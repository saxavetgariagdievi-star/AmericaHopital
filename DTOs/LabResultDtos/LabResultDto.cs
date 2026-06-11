using System.ComponentModel.DataAnnotations;

namespace MedicalServicePlatform.DTOs.LabResultDtos
{
    public class LabResultDto
    {
        public int Id { get; set; }
        [Required]
        [StringLength(100, ErrorMessage = "Result cannot exceed 100 characters")]
        public string Result { get; set; } = string.Empty;
        [Required]
        [StringLength(50, ErrorMessage = "Unit cannot exceed 50 characters")]
        public string Unit { get; set; } = string.Empty;
        [Required]
        [StringLength(100, ErrorMessage = "Reference range cannot exceed 100 characters")]
        public string ReferenceRange { get; set; } = string.Empty;
        public bool IsAbnormal { get; set; }
    }
}