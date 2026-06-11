using MedicalServicePlatform.DTOs.PrescriptionDtos;

namespace MedicalServicePlatform.Interfaces
{
    public interface IPrescriptionService
    {
        // CREATE
        Task<PrescriptionDto> PrescriptionCreateAsync(CreatePrescriptionDto dto);

        // GET ALL
        Task<List<PrescriptionDto>> PrescriptionsGetAllAsync();

        // GET BY ID
        Task<PrescriptionDto?> PrescriptionGetByIdAsync(int id);

        // UPDATE
        Task<PrescriptionDto?> PrescriptionUpdateAsync(int id, PrescriptionDto dto);

        // DELETE (HARD)
        Task<bool> PrescriptionDeleteAsync(int id);

        // GET BY PATIENT (MedicalRecord üzərindən)
        Task<List<PrescriptionDto>> GetPrescriptionsByPatientIdAsync(int patientId);

        // SEARCH
        Task<List<PrescriptionDto>> SearchPrescriptionsAsync(string keyword);
    }
}