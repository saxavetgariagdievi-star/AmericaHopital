using System.ComponentModel.DataAnnotations;
using MedicalServicePlatform.Modules.AppRole;

namespace MedicalServicePlatform.DTOs.AppointmentDtos
{
    public class AppointmentDto
    {
        [Required(ErrorMessage = "Id is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Id")]
        public int Id { get; set; }

        [Required(ErrorMessage = "PatientId is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid PatientId")]
        public int PatientId { get; set; }

        [Required(ErrorMessage = "DoctorId is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid DoctorId")]
        public int DoctorId { get; set; }

        public string? PatientName { get; set; }
        public string? DoctorName { get; set; }

        [Required(ErrorMessage = "Start time is required")]
        public TimeSpan StartTime { get; set; }

        [Required(ErrorMessage = "End time is required")]
        public TimeSpan EndTime { get; set; }

        [Required(ErrorMessage = "Appointment date is required")]
        public DateTime AppointmentDate { get; set; }

        [Required(ErrorMessage = "Status is required")]
        public AppointmentStatus Status { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}