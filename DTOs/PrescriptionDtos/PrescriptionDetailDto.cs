using System.ComponentModel.DataAnnotations;

namespace MedicalServicePlatform.DTOs.PrescriptionDtos
{
    public class PrescriptionDetailsDto : PrescriptionDto
    {
        [StringLength(200, ErrorMessage = "PatientName cannot exceed 200 characters")]
        public string? PatientName { get; set; }
        [StringLength(200, ErrorMessage = "DoctorName cannot exceed 200 characters")]
        public string? DoctorName { get; set; }
        [StringLength(1000, ErrorMessage = "Diagnosis cannot exceed 1000 characters")]
        public string? Diagnosis { get; set; }
    }
}