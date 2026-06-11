using System.ComponentModel.DataAnnotations;
using MedicalServicePlatform.Modules.Base;
using MedicalServicePlatform.Modules.BD;
using MedicalServicePlatform.Modules.RMST;

namespace MedicalServicePlatform.Modules.RM
{
    public class Room : BaseEntity
    {
        [Required(ErrorMessage = "Room name is required")]
        [StringLength(100, ErrorMessage = "Room name cannot exceed 100 characters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Room number is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid room number")]
        public int RoomNumber { get; set; }

        [Required(ErrorMessage = "Room status is required")]
        public RoomStatus RoomStatus { get; set; }

        [Required(ErrorMessage = "Capacity is required")]
        [Range(1, 100, ErrorMessage = "Capacity must be between 1 and 100")]
        public int Capacity { get; set; }

        public ICollection<Bed> Beds { get; set; } = new List<Bed>();
    }
}