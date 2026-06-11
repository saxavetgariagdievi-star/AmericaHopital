using MedicalServicePlatform.DTOs.DoctorDtos;
using MedicalServicePlatform.DTOs.PageDtos;

namespace MedicalServicePlatform.Interfaces
{
    public interface IDoctorService
    {
        Task<List<DoctorDto>> DoctorGetAllAsync();
        Task<DoctorDto?> DoctorGetById(int id);
        Task<DoctorDto> DoctorCreateAsync(CreateDoctorDto dto);
        Task<DoctorDto?> DoctorUpdateAsync(int id, UpdateDoctorDto dto);
        Task<bool> DoctorDeleteAsync(int id);
        Task<List<DoctorDto>> DoctorSearchAsync(string? query, int? departmentId, int page = 1, int pageSize = 10);
        Task<PagedResult<DoctorDto>> DoctorPagedAsync(int page = 1, int pageSize = 10);

    }
}