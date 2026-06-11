using System.ComponentModel.DataAnnotations;

namespace MedicalServicePlatform.DTOs.MedicalRecordDtos
{
    public class MedicalRecordDetailsDto : MedicalRecordDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "PatientId must be valid")]
        public int PatientId { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "DoctorId must be valid")]
        public int DoctorId { get; set; }

        public List<string>? Prescriptions { get; set; }
    }
}