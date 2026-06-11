using MedicalServicePlatform.DTOs.AppointmentDtos;

namespace MedicalServicePlatform.Interfaces
{
    public interface IAppointmentService
    {
        Task<List<AppointmentDto>> AppointmentGetAllAsync();
        Task<AppointmentDto?> AppointmentGetById(int id);
        Task<AppointmentDto> AppointmentCreateAsync(CreateAppointmentDto dto);
        Task<AppointmentDto?> AppointmentUpdateAsync(int id, UpdateAppointmentDto dto);
        Task<bool> AppointmentDeleteAsync(int id);
    }
}