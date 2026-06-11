using System.ComponentModel.DataAnnotations;

namespace MedicalServicePlatform.DTOs.DepartDtos
{
    public class UpdateDepartmentDto
    {
        [Required(ErrorMessage = "Department name is required")]
        [StringLength(100, ErrorMessage = "Department name cannot exceed 100 characters")]
        public string? Name { get; set; }
        [Required(ErrorMessage = "HospitalId is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid HospitalId")]
        public int HospitalId { get; set; }
    }
}