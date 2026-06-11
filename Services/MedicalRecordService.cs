using AutoMapper;
using MedicalServicePlatform.DTOs.MedicalRecordDtos;
using MedicalServicePlatform.Interfaces;
using MedicalServicePlatform.Modules.MD;
using MedicalServicePlatform.UnitOfWorks;
using Microsoft.EntityFrameworkCore;

namespace MedicalServicePlatform.Services
{
    public class MedicalRecordService : IMedicalRecordService
    {
        private readonly IUnitOfWork _work;
        private readonly IMapper _mapper;

        public MedicalRecordService(IUnitOfWork work, IMapper mapper)
        {
            _work = work;
            _mapper = mapper;
        }

        // ✅ GET ALL
        public async Task<List<MedicalRecordDto>> MedicalRecordsGetAllAsync()
        {
            var records = await _work.MedicalRecords.Query()
                .Include(x => x.Patient)
                .Where(x => !x.IsDeleted)
                .ToListAsync();

            return _mapper.Map<List<MedicalRecordDto>>(records);
        }

        // ✅ GET BY ID
        public async Task<MedicalRecordDto?> MedicalRecordGetByIdAsync(int id)
        {
            var record = await _work.MedicalRecords.Query()
                .Include(x => x.Patient)
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

            if (record == null) return null;

            return _mapper.Map<MedicalRecordDto>(record);
        }

        // ✅ CREATE
        public async Task<MedicalRecordDto> MedicalRecordCreateAsync(CreateMedicalRecordDto dto)
        {
            var entity = _mapper.Map<MedicalRecord>(dto);

            var patient = await _work.Patients.GetByIdAsync(dto.PatientId);
            if (patient == null)
                throw new Exception("Patient not found");

            entity.PatientId = patient.Id;

            await _work.MedicalRecords.AddAsync(entity);
            await _work.SaveAsync();

            return _mapper.Map<MedicalRecordDto>(entity);
        }

        // ✅ UPDATE
        public async Task<MedicalRecordDto?> MedicalRecordUpdateAsync(int id, UpdateMedicalRecordDto dto)
        {
            var record = await _work.MedicalRecords.GetByIdAsync(id);
            if (record == null || record.IsDeleted) return null;

            _mapper.Map(dto, record);

            if (dto.PatientId.HasValue)
            {
                var patient = await _work.Patients.GetByIdAsync(dto.PatientId.Value);
                if (patient != null)
                    record.PatientId = patient.Id;
            }

            _work.MedicalRecords.Update(record);
            await _work.SaveAsync();

            return _mapper.Map<MedicalRecordDto>(record);
        }

        // ✅ DELETE
        public async Task<bool> MedicalRecordDeleteAsync(int id)
        {
            var record = await _work.MedicalRecords.GetByIdAsync(id);
            if (record == null) return false;

            _work.MedicalRecords.Delete(record);
            await _work.SaveAsync();

            return true;
        }

        // ✅ SOFT DELETE
        public async Task<bool> SoftDeleteMedicalRecordAsync(int id)
        {
            var record = await _work.MedicalRecords.GetByIdAsync(id);
            if (record == null || record.IsDeleted) return false;

            record.IsDeleted = true;

            _work.MedicalRecords.Update(record);
            await _work.SaveAsync();

            return true;
        }

        // ✅ BY PATIENT
        public async Task<List<MedicalRecordDto>> GetMedicalRecordsByPatientIdAsync(int patientId)
        {
            var records = await _work.MedicalRecords.Query()
                .Include(x => x.Patient)
                .Where(x => x.PatientId == patientId && !x.IsDeleted)
                .ToListAsync();

            return _mapper.Map<List<MedicalRecordDto>>(records);
        }

        // ✅ SEARCH
        public async Task<List<MedicalRecordDto>> SearchMedicalRecordsAsync(string keyword)
        {
            var records = await _work.MedicalRecords.Query()
                .Include(x => x.Patient)
                .Where(x => !x.IsDeleted && x.Notes.Contains(keyword))
                .ToListAsync();

            return _mapper.Map<List<MedicalRecordDto>>(records);
        }
    }
}