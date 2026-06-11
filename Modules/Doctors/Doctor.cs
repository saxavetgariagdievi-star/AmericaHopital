
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MedicalServicePlatform.Modules.AP;
using MedicalServicePlatform.Modules.Base;
using MedicalServicePlatform.Modules.DP;

namespace MedicalServicePlatform.Modules.Doctors
{
    public class Doctor : BaseEntity
    {
        [Required(ErrorMessage = "First name is required")]
        [StringLength(90, ErrorMessage = "first name cannot exced 90 characters")]
        public string FirstName { get; set; } = string.Empty;
        [Required(ErrorMessage = "Last name is required")]
        [StringLength(90, ErrorMessage = "Last name cannot exced 90 characters")]
        public string LastName { get; set; } = string.Empty;
        [Url(ErrorMessage = "Please enter a valid imga URL")]
        public string ImgUrl { get; set; } = string.Empty;
        [Required(ErrorMessage = "Specialization is required")]
        [StringLength(110, ErrorMessage = "Specialization cannot exceed 110 characters")]
        public string Specialization { get; set; } = string.Empty;
        [StringLength(2000, ErrorMessage = "Biography cannot exceed 2000 characters")]
        public string Biography { get; set; } = string.Empty;
        [Required(ErrorMessage = "Department is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid DepartmentId")]
        public int DepartmentId { get; set; }
        [ForeignKey(nameof(DepartmentId))]
        public Department? Department { get; set; }
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = string.Empty;
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}