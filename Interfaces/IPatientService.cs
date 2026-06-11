using MedicalServicePlatform.DTOs.PatientDtos;

namespace MedicalServicePlatform.Interfaces
{
    public interface IPatientService
    {
        Task<List<PatientDto>> PatientGetAllAsync();
        Task<PatientDto?> PatientGetByIdAsync(int id);
        Task<PatientDto> PatientCreateAsync(CreatePatientDto dto);
        Task<PatientDto?> PatientUpdateAsync(int id, UpdatePatientDto dto);
        Task<bool> PatientDeleteAsync(int id);
    }
}