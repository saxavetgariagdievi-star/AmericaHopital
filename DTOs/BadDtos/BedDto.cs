using System.ComponentModel.DataAnnotations;

namespace MedicalServicePlatform.DTOs.BadDtos
{
    public class BedDto
    {
        [Required(ErrorMessage = "Id is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Id")]
        public int Id { get; set; }

        [StringLength(20, ErrorMessage = "Bed number cannot exceed 20 characters")]
        public string? BedNumber { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Invalid PatientId")]
        public int? PatientId { get; set; } // nullable (free bed allowed)

        public bool IsOccupied { get; set; }

        [Required(ErrorMessage = "RoomId is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid RoomId")]
        public int RoomId { get; set; }
    }
}