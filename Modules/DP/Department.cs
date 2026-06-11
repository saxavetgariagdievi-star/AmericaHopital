using System.ComponentModel.DataAnnotations;
using MedicalServicePlatform.Modules.Base;
using MedicalServicePlatform.Modules.Doctors;
using MedicalServicePlatform.Modules.HB;

namespace MedicalServicePlatform.Modules.DP
{
    public class Department : BaseEntity
    {
        [Required(ErrorMessage = "Department name is required")]
        [StringLength(100, ErrorMessage = "Department name cannot exceed 100 characters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "HospitalId is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid HospitalId")]
        public int HospitalId { get; set; }

        public Hospital Hospital { get; set; } = null!;

        public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
    }
}