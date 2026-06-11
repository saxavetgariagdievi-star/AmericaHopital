using System.ComponentModel.DataAnnotations;
using MedicalServicePlatform.Modules.RMST;

namespace MedicalServicePlatform.DTOs.RoomDtos
{
    public class UpdateRoomDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Room number")]
        public int RoomNumber { get; set; }

        [StringLength(100, ErrorMessage = "Room name cannot exceed 100 characters")]
        public string? Name { get; set; }

        public RoomStatus? Status { get; set; }

        [Range(1, 1000, ErrorMessage = "Capacity must be between 1 and 1000")]
        public int Capacity { get; set; }
    }
}