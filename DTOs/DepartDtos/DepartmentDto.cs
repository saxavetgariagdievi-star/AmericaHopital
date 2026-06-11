using System.ComponentModel.DataAnnotations;

namespace MedicalServicePlatform.DTOs.DepartDtos
{
    public class DepartmentDto
    {
        [Required(ErrorMessage = "Id is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Id")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Department name is required")]
        [StringLength(100, ErrorMessage = "Department name cannot exceed 100 characters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "HospitalId is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid HospitalId")]
        public int HospitalId { get; set; }

        [StringLength(150, ErrorMessage = "Hospital name cannot exceed 150 characters")]
        public string HospitalName { get; set; } = string.Empty;
    }
}