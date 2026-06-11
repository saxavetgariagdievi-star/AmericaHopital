using System.ComponentModel.DataAnnotations;
using MedicalServicePlatform.Modules.Base;
using MedicalServicePlatform.Modules.LB;

namespace MedicalServicePlatform.Modules.Lab
{
    public class LabResult : BaseEntity
    {
        [Required(ErrorMessage = "Result is required")]
        [StringLength(1000, ErrorMessage = "Result cannot exceed 1000 characters")]
        public string Result { get; set; } = string.Empty;

        [StringLength(50, ErrorMessage = "Unit cannot exceed 50 characters")]
        public string? Unit { get; set; }

        [StringLength(100, ErrorMessage = "Reference range cannot exceed 100 characters")]
        public string? ReferenceRange { get; set; }

        public bool IsAbnormal { get; set; }

        [Required(ErrorMessage = "LabTestId is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid LabTestId")]
        public int LabTestId { get; set; }

        public LabTest? LabTest { get; set; }
    }
}