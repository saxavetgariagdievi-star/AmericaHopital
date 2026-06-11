using System.ComponentModel.DataAnnotations;

namespace MedicalServicePlatform.DTOs.MedicalRecordDtos
{
    public class CreateMedicalRecordDto
    {
        [Required]
        [StringLength(2000)]
        public string Notes { get; set; } = string.Empty;
        [Required]
        [StringLength(1000)]
        public string Diagnosis { get; set; } = string.Empty;
        [Required]
        [StringLength(500)]
        public string Symptoms { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public DateTime VisitDate { get; set; } = DateTime.UtcNow;
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "PatientId must be valid")]
        public int PatientId { get; set; }
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "DoctorId must be valid")]
        public int DoctorId { get; set; }
    }
}