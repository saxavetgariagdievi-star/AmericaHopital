using System.ComponentModel.DataAnnotations;

namespace MedicalServicePlatform.DTOs.BadDtos
{
    public class AssignBedDto
    {
        [Required(ErrorMessage = "PatientId is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid PatientId")]
        public int PatientId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Invalid RoomId")]
        public int? RoomId { get; set; } // optional (auto-assign supported)

        [Range(1, int.MaxValue, ErrorMessage = "Invalid BedId")]
        public int? BedId { get; set; } // optional (manual selection)
    }
}