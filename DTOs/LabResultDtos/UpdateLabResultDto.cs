using System.ComponentModel.DataAnnotations;

namespace MedicalServicePlatform.DTOs.LabResultDtos
{
    public class UpdateLabResultDto
    {
        [StringLength(100)]
        public string? Result { get; set; }
        [StringLength(50)]
        public string? Unit { get; set; }
        [StringLength(100)]
        public string? ReferenceRange { get; set; }
        public bool? IsAbnormal { get; set; }

    }
}