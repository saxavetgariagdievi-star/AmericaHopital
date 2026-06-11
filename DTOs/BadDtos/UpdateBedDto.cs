using System.ComponentModel.DataAnnotations;

namespace MedicalServicePlatform.DTOs.BadDtos
{
    public class UpdateBedDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Invalid PatientId")]
        public int? PatientId { get; set; }
        [StringLength(20, ErrorMessage = "Bed number cannot exceed 20 characters")]
        public string? BedNumber { get; set; }
        public bool IsOccupied { get; set; }
    }
}