using AutoMapper;
using MedicalServicePlatform.DTOs.LabResultDtos;
using MedicalServicePlatform.Interfaces;
using MedicalServicePlatform.Modules.Lab;
using MedicalServicePlatform.Modules.LB;
using MedicalServicePlatform.UnitOfWorks;
using Microsoft.EntityFrameworkCore;

namespace MedicalServicePlatform.Services
{
    public class LabResultService : ILabResultService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public LabResultService(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<List<LabResultDto>> GetByTestIdAsync(int testId)
        {
            var results = await _uow.Query<LabResult>()
                .Where(x => x.LabTestId == testId)
                .Include(x => x.LabTest)
                .ToListAsync();

            return _mapper.Map<List<LabResultDto>>(results);
        }

        public async Task<LabResultDto?> GetByIdAsync(int id)
        {
            var result = await _uow.Query<LabResult>()
                .Include(x => x.LabTest)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (result == null) return null;

            return _mapper.Map<LabResultDto>(result);
        }

        public async Task<LabResultDto> CreateAsync(CreateLabResultDto dto)
        {
            var test = await _uow.Query<LabTest>()
                .FirstOrDefaultAsync(x => x.Id == dto.LabTestId);

            if (test == null)
                throw new Exception("Lab test not found");

            var result = new LabResult
            {
                Result = dto.Result,
                Unit = dto.Unit,
                ReferenceRange = dto.ReferenceRange,
                LabTestId = dto.LabTestId
            };

            // 🔥 abnormal logic
            if (!string.IsNullOrEmpty(dto.ReferenceRange))
            {
                result.IsAbnormal =
                    dto.Result.ToLower().Contains("high") ||
                    dto.Result.ToLower().Contains("low");
            }

            await _uow.LabResults.AddAsync(result);
            await _uow.SaveAsync();

            return _mapper.Map<LabResultDto>(result);
        }

        public async Task<LabResultDto?> UpdateAsync(int id, UpdateLabResultDto dto)
        {
            var result = await _uow.Query<LabResult>()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (result == null) return null;

            result.Result = dto.Result;
            result.Unit = dto.Unit;
            result.ReferenceRange = dto.ReferenceRange;

            result.IsAbnormal =
                dto.Result.ToLower().Contains("high") ||
                dto.Result.ToLower().Contains("low");

            _uow.LabResults.Update(result);
            await _uow.SaveAsync();

            return _mapper.Map<LabResultDto>(result);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var result = await _uow.Query<LabResult>()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (result == null) return false;

            _uow.LabResults.Delete(result);
            await _uow.SaveAsync();

            return true;
        }


    }
}