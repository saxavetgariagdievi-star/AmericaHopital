using System.ComponentModel.DataAnnotations;

namespace MedicalServicePlatform.DTOs.MedicalRecordDtos
{
    public class MedicalRecordDto
    {
        public int Id { get; set; }
        [Required]
        [StringLength(2000, ErrorMessage = "Notes cannot exceed 2000 characters")]
        public string Notes { get; set; } = string.Empty;
        [StringLength(1000)]
        public string? Diagnosis { get; set; }
        public string? ImageUrl { get; set; }
        [StringLength(500)]
        public string? Symptoms { get; set; }

        public DateTime VisitDate { get; set; }
        [StringLength(50)]
        public string? Status { get; set; }
        [StringLength(150)]
        public string? PatientName { get; set; }
    }
}