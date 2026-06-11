using System.ComponentModel.DataAnnotations;
using MedicalServicePlatform.Modules.RMST;

namespace MedicalServicePlatform.DTOs.BadDtos
{
    public class RoomDetailDto
    {
        [Required(ErrorMessage = "Id is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Id")]
        public int Id { get; set; }

        [StringLength(100, ErrorMessage = "Room name cannot exceed 100 characters")]
        public string? Name { get; set; }

        [Required(ErrorMessage = "Room number is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Room number")]
        public int RoomNumber { get; set; }

        [Required(ErrorMessage = "Room status is required")]
        public RoomStatus Status { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "TotalBeds cannot be negative")]
        public int TotalBeds { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "OccupiedBeds cannot be negative")]
        public int OccupiedBeds { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "FreeBeds cannot be negative")]
        public int FreeBeds { get; set; }

        public List<BedDto> Beds { get; set; } = new List<BedDto>();
    }
}