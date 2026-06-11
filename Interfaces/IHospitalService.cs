using MedicalServicePlatform.DTOs.HospitalDtos;

namespace MedicalServicePlatform.Interfaces
{
    public interface IHospitalService
    {
        Task<List<HospitalDto>> HospitalGetAllAsync();
        Task<HospitalDto?> HospitalGetByIdAsync(int id);
        Task<HospitalDto> HospitalCreateAsync(CreateHospitalDto dto);
        Task<HospitalDto?> HospitalUpdateAsync(int id, UpdateHospitalDto dto);
        Task<bool> HospitalDeleteAsync(int id);
    }
}