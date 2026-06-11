using System.ComponentModel.DataAnnotations;
using MedicalServicePlatform.Modules.AP;
using MedicalServicePlatform.Modules.Base;
using MedicalServicePlatform.Modules.GN;

namespace MedicalServicePlatform.Modules.PT
{
    public class Patient : BaseEntity
    {
        [Required(ErrorMessage = "First name is required")]
        [StringLength(50, ErrorMessage = "First name cannot exceed 50 characters")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required")]
        [StringLength(50, ErrorMessage = "Last name cannot exceed 50 characters")]
        public string LastName { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Invalid phone number format")]
        [StringLength(20, ErrorMessage = "Phone cannot exceed 20 characters")]
        public string? Phone { get; set; }
        public string ImgUrl { get; set; } = string.Empty;

        [Required(ErrorMessage = "Person number is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid person number")]
        public int PersonNumber { get; set; }

        [Required(ErrorMessage = "Birth date is required")]
        public DateTime BirthDate { get; set; }

        [Required(ErrorMessage = "Gender is required")]
        public Gender Gender { get; set; }

        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}