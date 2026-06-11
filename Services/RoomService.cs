using AutoMapper;
using MedicalServicePlatform.DTOs.RoomDtos;
using MedicalServicePlatform.Interfaces;
using MedicalServicePlatform.Modules.BD;
using MedicalServicePlatform.Modules.RM;
using MedicalServicePlatform.Modules.RMST;
using MedicalServicePlatform.UnitOfWorks;
using Microsoft.EntityFrameworkCore;

namespace MedicalServicePlatform.Services
{
    public class RoomService : IRoomService
    {
        private readonly IUnitOfWork _ofWork;
        private readonly IMapper _mapper;

        public RoomService(IUnitOfWork ofWork, IMapper mapper)
        {
            _ofWork = ofWork;
            _mapper = mapper;
        }

        // ================= CREATE ROOM =================
        public async Task<RoomDto> RoomCreateAsync(CreateRoomDto dto)
        {
            if (dto.Capacity <= 0)
                throw new Exception("Capacity must be greater than 0");

            var room = new Room
            {
                Name = dto.Name,
                RoomNumber = dto.RoomNumber,
                Capacity = dto.Capacity,
                RoomStatus = RoomStatus.Available
            };

            await _ofWork.Rooms.AddAsync(room);
            await _ofWork.SaveAsync();

            // AUTO CREATE BEDS
            for (int i = 1; i <= dto.Capacity; i++)
            {
                var bed = new Bed
                {
                    BedNumber = $"{room.RoomNumber}-{i}",
                    RoomId = room.Id,
                    IsOccupied = false,
                    PatientId = null
                };

                await _ofWork.Beds.AddAsync(bed);
            }

            await _ofWork.SaveAsync();

            return _mapper.Map<RoomDto>(room);
        }

        // ================= GET ALL ROOMS =================
        public async Task<List<RoomDto>> RoomGetAllAsync()
        {
            var rooms = await _ofWork.Rooms.Query()
                .Include(r => r.Beds)
                .ToListAsync();

            return _mapper.Map<List<RoomDto>>(rooms);
        }

        // ================= GET ROOM BY ID =================
        public async Task<RoomDto?> RoomGetByIdAsync(int id)
        {
            var room = await _ofWork.Rooms.Query()
                .Include(r => r.Beds)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (room == null)
                return null;

            return _mapper.Map<RoomDto>(room);
        }

        // ================= UPDATE ROOM =================
        public async Task<RoomDto?> RoomUpdateAsync(int id, UpdateRoomDto dto)
        {
            var room = await _ofWork.Rooms.Query()
                .Include(r => r.Beds)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (room == null)
                return null;

            room.Name = dto.Name ?? "";
            room.RoomNumber = dto.RoomNumber;
            room.Capacity = dto.Capacity;
            room.RoomStatus = (RoomStatus)dto.Status;

            _ofWork.Rooms.Update(room);
            await _ofWork.SaveAsync();

            return _mapper.Map<RoomDto>(room);
        }

        // ================= DELETE ROOM =================
        public async Task<bool> RoomDeleteAsync(int id)
        {
            var room = await _ofWork.Rooms.Query()
                .Include(r => r.Beds)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (room == null)
                return false;

            _ofWork.Rooms.Delete(room);
            await _ofWork.SaveAsync();

            return true;
        }

        // ================= ASSIGN BED TO PATIENT =================
        public async Task<bool> AssignBedToPatientAsync(int roomId, int bedId, int patientId)
        {
            var room = await _ofWork.Rooms.Query()
                .Include(r => r.Beds)
                .FirstOrDefaultAsync(r => r.Id == roomId);

            if (room == null)
                return false;

            if (room.RoomStatus == RoomStatus.Closed ||
                room.RoomStatus == RoomStatus.UnderMaintenance)
                return false;

            var bed = room.Beds.FirstOrDefault(b => b.Id == bedId);

            if (bed == null || bed.IsOccupied)
                return false;

            var patient = await _ofWork.Patients.GetByIdAsync(patientId);
            if (patient == null)
                return false;

            var alreadyAssigned = await _ofWork.Beds.Query()
                .AnyAsync(b => b.PatientId == patientId && b.IsOccupied);

            if (alreadyAssigned)
                return false;

            bed.IsOccupied = true;
            bed.PatientId = patientId;

            _ofWork.Beds.Update(bed);

            await UpdateRoomStatusAsync(roomId);
            await _ofWork.SaveAsync();

            return true;
        }

        // ================= RELEASE BED =================
        public async Task<bool> ReleaseBedAsync(int bedId)
        {
            var bed = await _ofWork.Beds.Query()
                .FirstOrDefaultAsync(b => b.Id == bedId);

            if (bed == null)
                return false;

            bed.IsOccupied = false;
            bed.PatientId = null;

            _ofWork.Beds.Update(bed);

            if (bed.RoomId > 0)
                await UpdateRoomStatusAsync(bed.RoomId);

            await _ofWork.SaveAsync();

            return true;
        }

        // ================= AVAILABLE ROOMS =================
        public async Task<List<RoomDto>> GetAvailableRoomsAsync()
        {
            var rooms = await _ofWork.Rooms.Query()
                .Include(r => r.Beds)
                .Where(r =>
                    r.RoomStatus != RoomStatus.Closed &&
                    r.RoomStatus != RoomStatus.UnderMaintenance)
                .ToListAsync();

            return _mapper.Map<List<RoomDto>>(rooms);
        }

        // ================= ICU ROOMS =================
        public async Task<List<RoomDto>> GetICURoomsAsync()
        {
            var rooms = await _ofWork.Rooms.Query()
                .Include(r => r.Beds)
                .Where(r => r.Name != null &&
                            r.Name.ToLower().Contains("icu"))
                .ToListAsync();

            return _mapper.Map<List<RoomDto>>(rooms);
        }

        public async Task UpdateRoomStatusAsync(int roomId)
        {
            var room = await _ofWork.Rooms.Query().Include(x => x.Beds)
            .FirstOrDefaultAsync(x => x.Id == roomId);
            if (room == null) return;
            if (room.RoomStatus == RoomStatus.Closed ||
            room.RoomStatus == RoomStatus.UnderMaintenance)
                return;

            if (!room.Beds.Any())
                room.RoomStatus = RoomStatus.Available;

            else if (room.Beds.All(x => x.IsOccupied))
                room.RoomStatus = RoomStatus.Full;

            else if (room.Beds.Any(c => c.IsOccupied))
                room.RoomStatus = RoomStatus.Occupied;

            else
                room.RoomStatus = RoomStatus.Available;
            _ofWork.Rooms.Update(room);
        }

    }
}