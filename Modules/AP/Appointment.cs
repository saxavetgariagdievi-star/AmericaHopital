using System.ComponentModel.DataAnnotations;
using MedicalServicePlatform.Modules.AppRole;
using MedicalServicePlatform.Modules.Base;
using MedicalServicePlatform.Modules.Doctors;
using MedicalServicePlatform.Modules.PT;

namespace MedicalServicePlatform.Modules.AP
{
    public class Appointment : BaseEntity
    {
        [Required(ErrorMessage = "PatientId is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid PatientId")]
        public int PatientId { get; set; }

        [Required(ErrorMessage = "DoctorId is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid DoctorId")]
        public int DoctorId { get; set; }

        public Patient? Patient { get; set; }
        public Doctor? Doctor { get; set; }

        [Required(ErrorMessage = "Appointment date is required")]
        public DateTime AppointmentDate { get; set; }

        [Required(ErrorMessage = "Start time is required")]
        public TimeSpan StartTime { get; set; }

        [Required(ErrorMessage = "End time is required")]
        public TimeSpan EndTime { get; set; }

        [Required(ErrorMessage = "Status is required")]
        public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending;
    }
}