using AutoMapper;
using MedicalServicePlatform.DTOs.PrescriptionDtos;
using MedicalServicePlatform.Interfaces;
using MedicalServicePlatform.Modules.RC;
using MedicalServicePlatform.UnitOfWorks;
using Microsoft.EntityFrameworkCore;

namespace MedicalServicePlatform.Services
{
    public class PrescriptionService : IPrescriptionService
    {
        private readonly IUnitOfWork _work;
        private readonly IMapper _mapper;

        public PrescriptionService(IUnitOfWork work, IMapper mapper)
        {
            _work = work;
            _mapper = mapper;
        }

        // ✅ GET ALL
        public async Task<List<PrescriptionDto>> PrescriptionsGetAllAsync()
        {
            var prescriptions = await _work.Prescriptions.Query()
                .Include(x => x.MedicalRecord)
                .ThenInclude(m => m.Patient)
                .ToListAsync();

            return _mapper.Map<List<PrescriptionDto>>(prescriptions);
        }

        // ✅ GET BY ID
        public async Task<PrescriptionDto?> PrescriptionGetByIdAsync(int id)
        {
            var prescription = await _work.Prescriptions.Query()
                .Include(x => x.MedicalRecord)
                .ThenInclude(x => x.Patient)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (prescription == null) return null;

            return _mapper.Map<PrescriptionDto>(prescription);
        }

        // ✅ CREATE
        public async Task<PrescriptionDto> PrescriptionCreateAsync(CreatePrescriptionDto dto)
        {
            var entity = _mapper.Map<Prescription>(dto);

            var record = await _work.MedicalRecords.GetByIdAsync(dto.MedicalRecordId);
            if (record == null || record.IsDeleted)
                throw new Exception("MedicalRecord not found");

            entity.MedicalRecordId = record.Id;

            await _work.Prescriptions.AddAsync(entity);
            await _work.SaveAsync();

            return _mapper.Map<PrescriptionDto>(entity);
        }

        // ✅ UPDATE
        public async Task<PrescriptionDto?> PrescriptionUpdateAsync(int id, PrescriptionDto dto)
        {
            var entity = await _work.Prescriptions.GetByIdAsync(id);
            if (entity == null) return null;

            _mapper.Map(dto, entity);

            _work.Prescriptions.Update(entity);
            await _work.SaveAsync();

            return _mapper.Map<PrescriptionDto>(entity);
        }

        // ✅ DELETE
        public async Task<bool> PrescriptionDeleteAsync(int id)
        {
            var entity = await _work.Prescriptions.GetByIdAsync(id);
            if (entity == null) return false;

            _work.Prescriptions.Delete(entity);
            await _work.SaveAsync();

            return true;
        }

        // ✅ GET BY PATIENT 🔥 (IMPORTANT)
        public async Task<List<PrescriptionDto>> GetPrescriptionsByPatientIdAsync(int patientId)
        {
            var prescriptions = await _work.Prescriptions.Query()
                .Include(x => x.MedicalRecord)
                .ThenInclude(m => m.Patient)
                .Where(x =>
                    x.MedicalRecord != null &&
                    x.MedicalRecord.PatientId == patientId &&
                    !x.MedicalRecord.IsDeleted)
                .ToListAsync();

            return _mapper.Map<List<PrescriptionDto>>(prescriptions);
        }

        // ✅ SEARCH
        public async Task<List<PrescriptionDto>> SearchPrescriptionsAsync(string keyword)
        {
            var prescriptions = await _work.Prescriptions.Query()
                .Include(x => x.MedicalRecord)
                .Where(x => x.Description.Contains(keyword))
                .ToListAsync();

            return _mapper.Map<List<PrescriptionDto>>(prescriptions);
        }
    }
}