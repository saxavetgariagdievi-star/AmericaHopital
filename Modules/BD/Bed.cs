using System.ComponentModel.DataAnnotations;
using MedicalServicePlatform.Modules.Base;
using MedicalServicePlatform.Modules.RM;

namespace MedicalServicePlatform.Modules.BD
{
    public class Bed : BaseEntity
    {
        [StringLength(20, ErrorMessage = "Bed number cannot exceed 20 characters")]
        public string? BedNumber { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Invalid PatientId")]
        public int? PatientId { get; set; }

        public bool IsOccupied { get; set; }

        [Required(ErrorMessage = "RoomId is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid RoomId")]
        public int RoomId { get; set; }

        public Room? Room { get; set; }
    }
}