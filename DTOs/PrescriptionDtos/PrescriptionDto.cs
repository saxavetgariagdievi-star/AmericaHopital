using System.ComponentModel.DataAnnotations;

namespace MedicalServicePlatform.DTOs.PrescriptionDtos
{
    public class PrescriptionDto
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Description is required")]
        public string Description { get; set; } = string.Empty;
        [Required(ErrorMessage = "Medication name is required")]
        public string MedicationName { get; set; } = string.Empty;
        [Required(ErrorMessage = "Dosage is required")]
        public string Dosage { get; set; } = string.Empty;
        [Range(1, 365, ErrorMessage = "DurationDays must be between 1 and 365")]
        public int DurationDays { get; set; }
        [Required(ErrorMessage = "StartDate is required")]
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public string Instructions { get; set; } = string.Empty;
        [Range(1, 1000, ErrorMessage = "Quantity must be between 1 and 1000")]
        public int Quantity { get; set; }
        [Range(0, 10, ErrorMessage = "RefillsAllowed must be between 0 and 10")]
        public int RefillsAllowed { get; set; }
        [Required(ErrorMessage = "Status is required")]
        public string Status { get; set; } = string.Empty;
        [Range(1, int.MaxValue, ErrorMessage = "MedicalRecordId must be greater than 0")]
        public int MedicalRecordId { get; set; }
        public string? PatientName { get; set; }
        public string? DoctorName { get; set; }
    }
}