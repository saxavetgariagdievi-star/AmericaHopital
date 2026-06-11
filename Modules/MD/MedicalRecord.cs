using System.ComponentModel.DataAnnotations;
using MedicalServicePlatform.Modules.Base;
using MedicalServicePlatform.Modules.DG;
using MedicalServicePlatform.Modules.Doctors;
using MedicalServicePlatform.Modules.PT;

namespace MedicalServicePlatform.Modules.MD
{
    public class MedicalRecord : BaseEntity
    {
        [Required(ErrorMessage = "Notes are required")]
        [StringLength(2000, ErrorMessage = "Notes cannot exceed 2000 characters")]
        public string Notes { get; set; } = string.Empty;

        [Required(ErrorMessage = "Diagnosis is required")]
        [StringLength(1000, ErrorMessage = "Diagnosis cannot exceed 1000 characters")]
        public string Diagnosis { get; set; } = string.Empty;

        [Required(ErrorMessage = "Symptoms are required")]
        [StringLength(1000, ErrorMessage = "Symptoms cannot exceed 1000 characters")]
        public string Symptoms { get; set; } = string.Empty;

        [Range(30, 45, ErrorMessage = "Temperature must be between 30 and 45")]
        public double? Temperature { get; set; }

        [Range(30, 250, ErrorMessage = "Heart rate must be between 30 and 250")]
        public int? HeartRate { get; set; }

        [StringLength(20, ErrorMessage = "Blood pressure cannot exceed 20 characters")]
        public string? BloodPressure { get; set; }

        public DateTime VisitDate { get; set; } = DateTime.UtcNow;

        [Required(ErrorMessage = "Status is required")]
        [StringLength(50, ErrorMessage = "Status cannot exceed 50 characters")]
        public string Status { get; set; } = "Active";

        [StringLength(500)]
        public string? ImageUrl { get; set; }

        [Required(ErrorMessage = "PatientId is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid PatientId")]
        public int PatientId { get; set; }

        public Patient? Patient { get; set; }

        [Required(ErrorMessage = "DoctorId is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid DoctorId")]
        public int DoctorId { get; set; }

        public Doctor? Doctor { get; set; }

        public ICollection<Diagnosis> Diagnoses { get; set; } = new List<Diagnosis>();
    }
}