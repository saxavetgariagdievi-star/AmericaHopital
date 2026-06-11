using AutoMapper;
using MedicalServicePlatform.DTOs.DepartDtos;
using MedicalServicePlatform.Interfaces;
using MedicalServicePlatform.Modules.DP;
using MedicalServicePlatform.UnitOfWorks;
using Microsoft.EntityFrameworkCore;

namespace MedicalServicePlatform.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IUnitOfWork _unit;
        private readonly IMapper _mapper;

        public DepartmentService(IUnitOfWork unit, IMapper mapper)
        {
            _unit = unit;
            _mapper = mapper;
        }

        // =========================
        // GET ALL
        // =========================
        public async Task<List<DepartmentDto>> DepartmentGetAllAsync()
        {
            var data = await _unit.Departments.GetAllAsync();
            var hospitals = await _unit.Hospitals.GetAllAsync();
            var result = data.Select(d =>
        {
            var hospital = hospitals.FirstOrDefault(h => h.Id == d.HospitalId);

            return new DepartmentDto
            {
                Id = d.Id,
                Name = d.Name,
                HospitalId = d.HospitalId,
                HospitalName = hospital?.HospitalName ?? ""
            };
        }).ToList();
            return result;
        }

        // =========================
        // GET BY ID
        // =========================
        public async Task<DepartmentDto?> DepartmentGetByIdAsync(int id)
        {
            var entity = await _unit.Departments.GetByIdAsync(id);
            if (entity == null) return null;
            var hospital = await _unit.Hospitals.GetByIdAsync(entity.HospitalId);
            return new DepartmentDto
            {
                Id = entity.Id,
                Name = entity.Name,
                HospitalId = entity.HospitalId,
                HospitalName = hospital?.HospitalName ?? ""
            };
        }

        // =========================
        // CREATE
        // =========================
        public async Task<DepartmentDto> DepartmentCreateAsync(CreateDepartmentDto dto)
        {
            var hospital = await _unit.Hospitals.GetByIdAsync(dto.HospitalId);

            if (hospital == null)
                throw new Exception("Hospital not found");

            var entity = new Department
            {
                Name = dto.Name ?? "",
                HospitalId = dto.HospitalId
            };

            await _unit.Departments.AddAsync(entity);
            await _unit.SaveAsync();

            return new DepartmentDto
            {
                Id = entity.Id,
                Name = entity?.Name ?? "",
                HospitalId = hospital.Id,
                HospitalName = hospital.HospitalName
            };
        }

        // =========================
        // UPDATE
        // =========================
        public async Task<DepartmentDto?> DepartmentUpdateAsync(int id, UpdateDepartmentDto dto)
        {
            var entity = await _unit.Departments.GetByIdAsync(id);

            if (entity == null)
                return null;

            var hospital = await _unit.Hospitals.GetByIdAsync(dto.HospitalId);

            if (hospital == null)
                throw new Exception("Hospital not found");

            entity.Name = dto.Name ?? "";
            entity.HospitalId = dto.HospitalId;

            _unit.Departments.Update(entity);
            await _unit.SaveAsync();

            return new DepartmentDto
            {
                Id = entity.Id,
                Name = entity?.Name ?? "",
                HospitalId = hospital.Id,
                HospitalName = hospital.HospitalName
            };
        }

        // =========================
        // DELETE
        // =========================
        public async Task<bool> DepartmentDeleteAsync(int id)
        {
            var entity = await _unit.Departments.GetByIdAsync(id);

            if (entity == null)
                return false;

            _unit.Departments.Delete(entity);
            await _unit.SaveAsync();

            return true;
        }
    }
}