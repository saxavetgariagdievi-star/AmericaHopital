using System.ComponentModel.DataAnnotations;
using MedicalServicePlatform.Modules.Base;
using MedicalServicePlatform.Modules.Doctors;
using MedicalServicePlatform.Modules.MD;
using MedicalServicePlatform.Modules.PRST;

namespace MedicalServicePlatform.Modules.RC
{
    public class Prescription : BaseEntity
    {
        [Required(ErrorMessage = "Description is required")]
        [StringLength(2000, ErrorMessage = "Description cannot exceed 2000 characters")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Medication name is required")]
        [StringLength(150, ErrorMessage = "Medication name cannot exceed 150 characters")]
        public string MedicationName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Dosage is required")]
        [StringLength(100, ErrorMessage = "Dosage cannot exceed 100 characters")]
        public string Dosage { get; set; } = string.Empty;

        [Required(ErrorMessage = "Duration is required")]
        [Range(1, 365, ErrorMessage = "Duration must be between 1 and 365 days")]
        public int DurationDays { get; set; }

        [StringLength(1000, ErrorMessage = "Instructions cannot exceed 1000 characters")]
        public string Instructions { get; set; } = string.Empty;

        [Required(ErrorMessage = "Quantity is required")]
        [Range(1, 10000, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Refills allowed is required")]
        [Range(0, 20, ErrorMessage = "Refills allowed must be between 0 and 20")]
        public int RefillsAllowed { get; set; }

        [Required(ErrorMessage = "Status is required")]
        public PrescriptionStatus Status { get; set; } = PrescriptionStatus.Active;

        [Required(ErrorMessage = "MedicalRecordId is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid MedicalRecordId")]
        public int MedicalRecordId { get; set; }

        public MedicalRecord? MedicalRecord { get; set; }

        [Required(ErrorMessage = "DoctorId is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid DoctorId")]
        public int DoctorId { get; set; }

        public Doctor? Doctor { get; set; }
    }
}