using MedicalServicePlatform.DTOs.LabResultDtos;

namespace MedicalServicePlatform.Interfaces
{
    public interface ILabResultService
    {
        Task<List<LabResultDto>> GetByTestIdAsync(int testId);
        Task<LabResultDto?> GetByIdAsync(int id);
        Task<LabResultDto> CreateAsync(CreateLabResultDto dto);
        Task<LabResultDto?> UpdateAsync(int id, UpdateLabResultDto dto);
        Task<bool> DeleteAsync(int id);
    }
}