using System.ComponentModel.DataAnnotations;

namespace MedicalServicePlatform.DTOs.MedicalRecordDtos
{
    public class UpdateMedicalRecordDto
    {
        [StringLength(2000)]
        public string? Notes { get; set; }
        [StringLength(1000)]
        public string? Diagnosis { get; set; }
        [StringLength(500)]
        public string? Symptoms { get; set; }
        public string? ImageUrl { get; set; }

        public DateTime? VisitDate { get; set; }
        [StringLength(50)]
        public string? Status { get; set; }
        [Range(1, int.MaxValue)]
        public int? PatientId { get; set; }
        [Range(1, int.MaxValue)]
        public int? DoctorId { get; set; }
    }
}