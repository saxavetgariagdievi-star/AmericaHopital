using AutoMapper;
using MedicalServicePlatform.DTOs.BadDtos;
using MedicalServicePlatform.Interfaces;
using MedicalServicePlatform.Modules.BD;
using MedicalServicePlatform.UnitOfWorks;
using Microsoft.EntityFrameworkCore;

namespace MedicalServicePlatform.Services
{
    public class BedService : IBedService
    {
        private readonly IUnitOfWork _ofWork;
        private readonly IMapper _mapper;
        private readonly IRoomService _roomService; // 🔥 FIX

        public BedService(
            IUnitOfWork ofWork,
            IMapper mapper,
            IRoomService roomService)
        {
            _ofWork = ofWork;
            _mapper = mapper;
            _roomService = roomService;
        }

        // =========================
        // GET ALL
        // =========================
        public async Task<List<BedDto>> GetAllAsync()
        {
            var beds = await _ofWork.Beds.Query().ToListAsync();
            return _mapper.Map<List<BedDto>>(beds);
        }

        // =========================
        // GET BY ID
        // =========================
        public async Task<BedDto?> GetByIdAsync(int id)
        {
            var bed = await _ofWork.Beds.GetByIdAsync(id);
            if (bed == null) return null;

            return _mapper.Map<BedDto>(bed);
        }

        // =========================
        // CREATE
        // =========================
        public async Task<BedDto> CreateAsync(CreateBedDto dto)
        {
            var bed = _mapper.Map<Bed>(dto);

            await _ofWork.Beds.AddAsync(bed);
            await _ofWork.SaveAsync();

            return _mapper.Map<BedDto>(bed);
        }

        // =========================
        // UPDATE
        // =========================
        public async Task<BedDto?> UpdateAsync(int id, UpdateBedDto dto)
        {
            var bed = await _ofWork.Beds.GetByIdAsync(id);
            if (bed == null) return null;

            _mapper.Map(dto, bed);

            _ofWork.Beds.Update(bed);
            await _ofWork.SaveAsync();

            return _mapper.Map<BedDto>(bed);
        }

        // =========================
        // DELETE
        // =========================
        public async Task<bool> DeleteAsync(int id)
        {
            var bed = await _ofWork.Beds.GetByIdAsync(id);
            if (bed == null) return false;

            _ofWork.Beds.Delete(bed);
            await _ofWork.SaveAsync();

            return true;
        }

        // =========================
        // GET AVAILABLE BEDS
        // =========================
        public async Task<List<BedDto>> GetAvailableBedsAsync()
        {
            var beds = await _ofWork.Beds
                .Query()
                .Where(b => !b.IsOccupied)
                .ToListAsync();

            return _mapper.Map<List<BedDto>>(beds);
        }

        // =========================
        // ASSIGN PATIENT (🔥 FIXED)
        // =========================
        public async Task<bool> AssignToPatientAsync(int bedId, int patientId)
        {
            var bed = await _ofWork.Beds.GetByIdAsync(bedId);
            if (bed == null || bed.IsOccupied)
                return false;

            var patient = await _ofWork.Patients.GetByIdAsync(patientId);
            if (patient == null)
                return false;

            // 🔥 əlavə business rule
            var alreadyAssigned = await _ofWork.Beds
                .Query()
                .AnyAsync(b => b.PatientId == patientId && b.IsOccupied);

            if (alreadyAssigned)
                return false;

            bed.IsOccupied = true;
            bed.PatientId = patientId;

            _ofWork.Beds.Update(bed);

            // 🔥 Room status update
            if (bed.RoomId > 0)
                await _roomService.UpdateRoomStatusAsync(bed.RoomId);

            await _ofWork.SaveAsync();
            return true;
        }

        // =========================
        // RELEASE BED (🔥 FIXED)
        // =========================
        public async Task<bool> ReleaseAsync(int bedId)
        {
            var bed = await _ofWork.Beds.GetByIdAsync(bedId);
            if (bed == null) return false;

            bed.IsOccupied = false;
            bed.PatientId = null;

            _ofWork.Beds.Update(bed);

            // 🔥 Room update əlavə etdik
            if (bed.RoomId > 0)
                await _roomService.UpdateRoomStatusAsync(bed.RoomId);

            await _ofWork.SaveAsync();

            return true;
        }
    }
}