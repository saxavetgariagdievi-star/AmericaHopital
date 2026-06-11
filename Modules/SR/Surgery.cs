using System.ComponentModel.DataAnnotations;
using MedicalServicePlatform.Modules.Base;
using MedicalServicePlatform.Modules.PT;

namespace MedicalServicePlatform.Modules.SR
{
    public class Surgery : BaseEntity
    {
        [Required(ErrorMessage = "Surgery name is required")]
        [StringLength(150, ErrorMessage = "Surgery name cannot exceed 150 characters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "PatientId is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid PatientId")]
        public int PatientId { get; set; }

        public Patient? Patient { get; set; }
    }
}