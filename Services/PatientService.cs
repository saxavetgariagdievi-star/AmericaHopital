using AutoMapper;
using MedicalServicePlatform.DTOs.PatientDtos;
using MedicalServicePlatform.Interfaces;
using MedicalServicePlatform.Modules.PT;
using MedicalServicePlatform.UnitOfWorks;

namespace MedicalServicePlatform.Services
{
    public class PatientService : IPatientService
    {
        private readonly IUnitOfWork _unit;
        private readonly IMapper _mapper;

        public PatientService(IUnitOfWork unit, IMapper mapper)
        {
            _unit = unit;
            _mapper = mapper;
        }

        // CREATE
        public async Task<PatientDto> PatientCreateAsync(CreatePatientDto dto)
        {
            var entity = _mapper.Map<Patient>(dto);

            await _unit.Patients.AddAsync(entity);
            await _unit.SaveAsync();

            return _mapper.Map<PatientDto>(entity);
        }

        // DELETE
        public async Task<bool> PatientDeleteAsync(int id)
        {
            var entity = await _unit.Patients.GetByIdAsync(id);
            if (entity == null) return false;

            _unit.Patients.Delete(entity);
            await _unit.SaveAsync();

            return true;
        }

        // GET ALL
        public async Task<List<PatientDto>> PatientGetAllAsync()
        {
            var entities = await _unit.Patients.GetAllAsync();

            return _mapper.Map<List<PatientDto>>(entities);
        }

        // GET BY ID
        public async Task<PatientDto?> PatientGetByIdAsync(int id)
        {
            var entity = await _unit.Patients.GetByIdAsync(id);
            if (entity == null) return null;

            return _mapper.Map<PatientDto>(entity);
        }

        // UPDATE
        public async Task<PatientDto?> PatientUpdateAsync(int id, UpdatePatientDto dto)
        {
            var entity = await _unit.Patients.GetByIdAsync(id);
            if (entity == null) return null;

            // mövcud entity üzərinə map edir
            _mapper.Map(dto, entity);

            _unit.Patients.Update(entity);
            await _unit.SaveAsync();

            return _mapper.Map<PatientDto>(entity);
        }
    }
}