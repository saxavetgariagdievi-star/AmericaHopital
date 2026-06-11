using AutoMapper;
using MedicalServicePlatform.DTOs.LabTestDtos;
using MedicalServicePlatform.Interfaces;
using MedicalServicePlatform.Modules.LB;
using MedicalServicePlatform.Modules.PT;
using MedicalServicePlatform.UnitOfWorks;
using Microsoft.EntityFrameworkCore;

namespace MedicalServicePlatform.Services
{
    public class LabTestService : ILabTestService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public LabTestService(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        // =========================
        // GET ALL
        // =========================
        public async Task<List<LabTestDto>> GetAllAsync()
        {
            var tests = await _uow.Query<LabTest>()
                .Include(x => x.Patient)
                .AsNoTracking()
                .ToListAsync();

            return _mapper.Map<List<LabTestDto>>(tests);
        }

        // =========================
        // GET BY ID
        // =========================
        public async Task<LabTestDto?> GetByIdAsync(int id)
        {
            var test = await _uow.Query<LabTest>()
                .Include(x => x.Patient)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (test == null)
                return null;

            return _mapper.Map<LabTestDto>(test);
        }

        // =========================
        // GET BY PATIENT ID
        // =========================
        public async Task<List<LabTestDto>> GetByPatientIdAsync(int patientId)
        {
            var tests = await _uow.Query<LabTest>()
                .Where(x => x.PatientId == patientId)
                .Include(x => x.Patient)
                .AsNoTracking()
                .ToListAsync();

            return _mapper.Map<List<LabTestDto>>(tests);
        }

        // =========================
        // CREATE
        // =========================
        public async Task<LabTestDto> CreateAsync(CreateLabTestDto dto)
        {
            var patient = await _uow.Query<Patient>()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == dto.PatientId);

            if (patient == null)
                throw new Exception("Patient not found");

            var test = new LabTest
            {
                TestName = dto.TestName,
                PatientId = dto.PatientId
            };

            await _uow.LabTests.AddAsync(test);
            await _uow.SaveAsync();

            // reload with relation (for mapper)
            var created = await _uow.Query<LabTest>()
                .Include(x => x.Patient)
                .FirstOrDefaultAsync(x => x.Id == test.Id);

            return _mapper.Map<LabTestDto>(created);
        }

        // =========================
        // DELETE
        // =========================
        public async Task<bool> DeleteAsync(int id)
        {
            var test = await _uow.Query<LabTest>()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (test == null)
                return false;

            _uow.LabTests.Delete(test);
            await _uow.SaveAsync();

            return true;
        }
    }
}