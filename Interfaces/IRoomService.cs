using MedicalServicePlatform.DTOs.RoomDtos;

namespace MedicalServicePlatform.Interfaces
{
    public interface IRoomService
    {
        Task<List<RoomDto>> RoomGetAllAsync();
        Task<RoomDto?> RoomGetByIdAsync(int id);
        Task<RoomDto> RoomCreateAsync(CreateRoomDto dto);
        Task<RoomDto?> RoomUpdateAsync(int id, UpdateRoomDto dto);
        Task<bool> RoomDeleteAsync(int id);
        Task<List<RoomDto>> GetAvailableRoomsAsync();
        Task<List<RoomDto>> GetICURoomsAsync();
        Task<bool> AssignBedToPatientAsync(int roomId, int bedId, int patientId);
        Task<bool> ReleaseBedAsync(int bedId);
        Task UpdateRoomStatusAsync(int roomId);
    }
}