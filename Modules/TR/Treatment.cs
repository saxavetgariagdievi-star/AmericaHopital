using System.ComponentModel.DataAnnotations;
using MedicalServicePlatform.Modules.Base;
using MedicalServicePlatform.Modules.DG;

namespace MedicalServicePlatform.Modules.TR
{
    public class Treatment : BaseEntity
    {
        [Required(ErrorMessage = "Description is required")]
        [StringLength(2000, ErrorMessage = "Description cannot exceed 2000 characters")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "DiagnosisId is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid DiagnosisId")]
        public int DiagnosisId { get; set; }

        public Diagnosis? Diagnosis { get; set; }
    }
}