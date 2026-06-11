using MedicalServicePlatform.DTOs.LabTestDtos;

namespace MedicalServicePlatform.Interfaces
{
    public interface ILabTestService
    {
        Task<List<LabTestDto>> GetAllAsync();
        Task<LabTestDto?> GetByIdAsync(int id);
        Task<List<LabTestDto>> GetByPatientIdAsync(int patientId);
        Task<LabTestDto> CreateAsync(CreateLabTestDto dto);
        Task<bool> DeleteAsync(int id);
    }
}