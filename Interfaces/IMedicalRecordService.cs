using MedicalServicePlatform.DTOs.MedicalRecordDtos;

namespace MedicalServicePlatform.Interfaces
{
    public interface IMedicalRecordService
    {
        // CREATE
        Task<MedicalRecordDto> MedicalRecordCreateAsync(CreateMedicalRecordDto dto);

        // GET ALL
        Task<List<MedicalRecordDto>> MedicalRecordsGetAllAsync();

        // GET BY ID
        Task<MedicalRecordDto?> MedicalRecordGetByIdAsync(int id);

        // UPDATE
        Task<MedicalRecordDto?> MedicalRecordUpdateAsync(int id, UpdateMedicalRecordDto dto);

        // DELETE (HARD)
        Task<bool> MedicalRecordDeleteAsync(int id);

        // SOFT DELETE
        Task<bool> SoftDeleteMedicalRecordAsync(int id);

        // BY PATIENT
        Task<List<MedicalRecordDto>> GetMedicalRecordsByPatientIdAsync(int patientId);

        // SEARCH
        Task<List<MedicalRecordDto>> SearchMedicalRecordsAsync(string keyword);
    }
}