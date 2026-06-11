using System.ComponentModel.DataAnnotations;

namespace MedicalServicePlatform.DTOs.DiagnosisDto
{
    public class DiagnosisDto
    {
        [Required(ErrorMessage = "Id is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Id")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Description is required")]
        [StringLength(2000, ErrorMessage = "Description cannot exceed 2000 characters")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "MedicalRecordId is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid MedicalRecordId")]
        public int MedicalRecordId { get; set; }
    }
}