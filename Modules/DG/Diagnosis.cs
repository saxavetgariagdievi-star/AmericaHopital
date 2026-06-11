using System.ComponentModel.DataAnnotations;
using MedicalServicePlatform.Modules.Base;
using MedicalServicePlatform.Modules.MD;

namespace MedicalServicePlatform.Modules.DG
{
    public class Diagnosis : BaseEntity
    {
        [Required(ErrorMessage = "Description is required")]
        [StringLength(2000, ErrorMessage = "Description cannot exceed 2000 characters")]
        public string Description { get; set; } = string.Empty;
        [Required(ErrorMessage = "MedicalRecordId is required")]
        [Range(0, int.MaxValue, ErrorMessage = "Invalid MedicalRecordId")]
        public int MedicalRecordId { get; set; }
        public MedicalRecord? MedicalRecord { get; set; }
    }
}