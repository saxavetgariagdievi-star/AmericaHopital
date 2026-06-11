using System.ComponentModel.DataAnnotations;
using MedicalServicePlatform.Modules.Base;
using MedicalServicePlatform.Modules.Lab;
using MedicalServicePlatform.Modules.PT;

namespace MedicalServicePlatform.Modules.LB
{
    public class LabTest : BaseEntity
    {
        [Required(ErrorMessage = "Test name is required")]
        [StringLength(150, ErrorMessage = "Test name cannot exceed 150 characters")]
        public string TestName { get; set; } = string.Empty;

        [Required(ErrorMessage = "PatientId is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid PatientId")]
        public int PatientId { get; set; }

        public Patient? Patient { get; set; }

        public ICollection<LabResult> LabResults { get; set; } = new List<LabResult>();
    }
}