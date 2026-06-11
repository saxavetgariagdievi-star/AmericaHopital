using System.ComponentModel.DataAnnotations;

namespace MedicalServicePlatform.DTOs.BadDtos
{
    public class CreateBedDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Invalid PatientId")]
        public int? PatientId { get; set; }
        [StringLength(20, ErrorMessage = "Bed number cannot exceed 20 characters")]
        public string? BedNumber { get; set; }
        [Required(ErrorMessage = "RoomId is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid RoomId")]
        public int RoomId { get; set; }
    }
}