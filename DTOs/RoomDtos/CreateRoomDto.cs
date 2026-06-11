using System.ComponentModel.DataAnnotations;
using MedicalServicePlatform.Modules.RMST;

namespace MedicalServicePlatform.DTOs.RoomDtos
{
    public class CreateRoomDto
    {
        [Required(ErrorMessage = "Room name is required")]
        [StringLength(100, ErrorMessage = "Room name cannot exceed 100 characters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Room number is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Room number")]
        public int RoomNumber { get; set; }

        // ⚠️ usually backend sets this automatically
        public RoomStatus Status { get; set; } = RoomStatus.Available;

        [Required(ErrorMessage = "Capacity is required")]
        [Range(1, 1000, ErrorMessage = "Capacity must be between 1 and 1000")]
        public int Capacity { get; set; }
    }
}