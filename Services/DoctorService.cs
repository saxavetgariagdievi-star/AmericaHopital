using AutoMapper;
using MedicalServicePlatform.DTOs.DoctorDtos;
using MedicalServicePlatform.DTOs.PageDtos;
using MedicalServicePlatform.Interfaces;
using MedicalServicePlatform.Modules.Doctors;
using MedicalServicePlatform.UnitOfWorks;
using Microsoft.EntityFrameworkCore;

namespace MedicalServicePlatform.Services
{
    public class DoctorService : IDoctorService
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _work;

        public DoctorService(IMapper mapper, IUnitOfWork work)
        {
            _mapper = mapper;
            _work = work;
        }

        // CREATE
        public async Task<DoctorDto> DoctorCreateAsync(CreateDoctorDto dto)
        {
            var department = await _work.Departments.GetByIdAsync(dto.DepartmentId);

            if (department == null)
                throw new Exception("Department not found");

            var doctor = _mapper.Map<Doctor>(dto);

            doctor.DepartmentId = department.Id;

            await _work.Doctors.AddAsync(doctor);
            await _work.SaveAsync();

            var result = await _work.Doctors.Query()
                .Include(x => x.Department)
                .FirstOrDefaultAsync(x => x.Id == doctor.Id);

            return _mapper.Map<DoctorDto>(result);
        }

        // GET ALL
        public async Task<List<DoctorDto>> DoctorGetAllAsync()
        {
            var doctors = await _work.Doctors.Query()
                .Include(x => x.Department)
                .ToListAsync();

            return _mapper.Map<List<DoctorDto>>(doctors);
        }

        // GET BY ID
        public async Task<DoctorDto?> DoctorGetById(int id)
        {
            var doctor = await _work.Doctors.Query()
                .Include(x => x.Department)
                .FirstOrDefaultAsync(x => x.Id == id);

            return _mapper.Map<DoctorDto>(doctor);
        }

        // UPDATE
        public async Task<DoctorDto?> DoctorUpdateAsync(int id, UpdateDoctorDto dto)
        {
            var doctor = await _work.Doctors.GetByIdAsync(id);

            if (doctor == null)
                return null;

            _mapper.Map(dto, doctor);

            if (dto.DepartmentId.HasValue)
            {
                var department = await _work.Departments.GetByIdAsync(dto.DepartmentId.Value);

                if (department != null)
                {
                    doctor.DepartmentId = department.Id;
                }
            }

            _work.Doctors.Update(doctor);
            await _work.SaveAsync();

            var updatedDoctor = await _work.Doctors.Query()
                .Include(x => x.Department)
                .FirstOrDefaultAsync(x => x.Id == id);

            return _mapper.Map<DoctorDto>(updatedDoctor);
        }

        // DELETE
        public async Task<bool> DoctorDeleteAsync(int id)
        {
            var doctor = await _work.Doctors.GetByIdAsync(id);

            if (doctor == null)
                return false;

            _work.Doctors.Delete(doctor);
            await _work.SaveAsync();

            return true;
        }

        public async Task<List<DoctorDto>> DoctorSearchAsync(
        string? query,
        int? departmentId,
        int page = 1,
        int pageSize = 10)
        {
            var doctorsQuery = _work.Doctors.Query()
                .Include(x => x.Department)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(query))
            {
                doctorsQuery = doctorsQuery.Where(d =>
                    EF.Functions.Like(d.FirstName, $"%{query}%") ||
                    EF.Functions.Like(d.LastName, $"%{query}%") ||
                    EF.Functions.Like(d.Specialization, $"%{query}%")
                );
            }

            if (departmentId.HasValue)
            {
                doctorsQuery = doctorsQuery.Where(d => d.DepartmentId == departmentId.Value);
            }

            var doctors = await doctorsQuery
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return _mapper.Map<List<DoctorDto>>(doctors);
        }

        public async Task<PagedResult<DoctorDto>> DoctorPagedAsync(int page = 1, int pageSize = 10)
        {
            var query = _work.Doctors.Query()
            .Include(x => x.Department)
            .AsQueryable();

            var totalAcount = await query.CountAsync();
            var doctors = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

            return new PagedResult<DoctorDto>
            {
                Items = _mapper.Map<List<DoctorDto>>(doctors),
                TotalCount = totalAcount,
                Page = page,
                PageSize = pageSize
            };

        }
    }
}