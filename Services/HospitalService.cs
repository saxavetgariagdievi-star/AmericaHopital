using AutoMapper;
using MedicalServicePlatform.DTOs.HospitalDtos;
using MedicalServicePlatform.Interfaces;
using MedicalServicePlatform.Modules.HB;
using MedicalServicePlatform.UnitOfWorks;

namespace MedicalServicePlatform.Services
{
    public class HospitalService : IHospitalService
    {
        private readonly IUnitOfWork _unit;
        private readonly IMapper _mapper;

        public HospitalService(IUnitOfWork unit, IMapper mapper)
        {
            _unit = unit;
            _mapper = mapper;
        }

        // =========================
        // GET ALL
        // =========================
        public async Task<List<HospitalDto>> HospitalGetAllAsync()
        {
            var entities = await _unit.Hospitals.GetAllAsync();

            return _mapper.Map<List<HospitalDto>>(entities);
        }

        // =========================
        // GET BY ID
        // =========================
        public async Task<HospitalDto?> HospitalGetByIdAsync(int id)
        {
            var entity = await _unit.Hospitals.GetByIdAsync(id);

            if (entity == null)
                return null;

            return _mapper.Map<HospitalDto>(entity);
        }

        // =========================
        // CREATE
        // =========================
        public async Task<HospitalDto> HospitalCreateAsync(CreateHospitalDto dto)
        {
            var entity = _mapper.Map<Hospital>(dto);

            await _unit.Hospitals.AddAsync(entity);
            await _unit.SaveAsync();

            return _mapper.Map<HospitalDto>(entity);
        }

        // =========================
        // UPDATE
        // =========================
        public async Task<HospitalDto?> HospitalUpdateAsync(int id, UpdateHospitalDto dto)
        {
            var entity = await _unit.Hospitals.GetByIdAsync(id);

            if (entity == null)
                return null;

            _mapper.Map(dto, entity);

            _unit.Hospitals.Update(entity);
            await _unit.SaveAsync();

            return _mapper.Map<HospitalDto>(entity);
        }

        // =========================
        // DELETE
        // =========================
        public async Task<bool> HospitalDeleteAsync(int id)
        {
            var entity = await _unit.Hospitals.GetByIdAsync(id);

            if (entity == null)
                return false;

            _unit.Hospitals.Delete(entity);
            await _unit.SaveAsync();

            return true;
        }
    }
}