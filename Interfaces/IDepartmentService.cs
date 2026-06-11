using MedicalServicePlatform.DTOs.DepartDtos;

namespace MedicalServicePlatform.Interfaces
{
    public interface IDepartmentService
    {
        Task<List<DepartmentDto>> DepartmentGetAllAsync();
        Task<DepartmentDto?> DepartmentGetByIdAsync(int id);
        Task<DepartmentDto> DepartmentCreateAsync(CreateDepartmentDto dto);
        Task<DepartmentDto?> DepartmentUpdateAsync(int id, UpdateDepartmentDto dto);
        Task<bool> DepartmentDeleteAsync(int id);
    }
}