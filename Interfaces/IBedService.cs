using MedicalServicePlatform.DTOs.BadDtos;

namespace MedicalServicePlatform.Interfaces
{
    public interface IBedService
    {
        Task<List<BedDto>> GetAllAsync();
        Task<BedDto?> GetByIdAsync(int id);
        Task<BedDto> CreateAsync(CreateBedDto dto);
        Task<BedDto?> UpdateAsync(int id, UpdateBedDto dto);
        Task<bool> DeleteAsync(int id);

        // 🔥 Hospital logic
        Task<bool> AssignToPatientAsync(int bedId, int patientId);
        Task<bool> ReleaseAsync(int bedId);
        Task<List<BedDto>> GetAvailableBedsAsync();
    }
}