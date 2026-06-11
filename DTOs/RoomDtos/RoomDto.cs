using System.ComponentModel.DataAnnotations;
using MedicalServicePlatform.DTOs.BadDtos;
using MedicalServicePlatform.Modules.RMST;

namespace MedicalServicePlatform.DTOs.RoomDtos
{
    public class RoomDto
    {
        [Required(ErrorMessage = "Id is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Id")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Room name is required")]
        [StringLength(100, ErrorMessage = "Room name cannot exceed 100 characters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Room number is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Room number")]
        public int? RoomNumber { get; set; }

        [Required(ErrorMessage = "Room status is required")]
        public RoomStatus Status { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Capacity cannot be negative")]
        public int? Capacity { get; set; }

        // 🔥 Always initialized (safer for UI)
        public List<BedDto> Beds { get; set; } = new List<BedDto>();
    }
}