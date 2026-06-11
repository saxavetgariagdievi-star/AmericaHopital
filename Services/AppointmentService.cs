using AutoMapper;
using MedicalServicePlatform.DTOs.AppointmentDtos;
using MedicalServicePlatform.Interfaces;
using MedicalServicePlatform.Modules.AP;
using MedicalServicePlatform.Modules.AppRole;
using MedicalServicePlatform.UnitOfWorks;
using Microsoft.EntityFrameworkCore;

namespace MedicalServicePlatform.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IUnitOfWork _work;
        private readonly IMapper _mapper;

        public AppointmentService(IUnitOfWork work, IMapper mapper)
        {
            _work = work;
            _mapper = mapper;
        }

        // 📌 GET ALL
        public async Task<List<AppointmentDto>> AppointmentGetAllAsync()
        {
            var appointments = await _work.Appointments.Query()
                .Include(x => x.Doctor)
                .Include(x => x.Patient)
                .ToListAsync();

            return _mapper.Map<List<AppointmentDto>>(appointments);
        }

        // 📌 GET BY ID
        public async Task<AppointmentDto?> AppointmentGetById(int id)
        {
            var appointment = await _work.Appointments.Query()
                .Include(x => x.Doctor)
                .Include(x => x.Patient)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (appointment == null)
                return null;

            return _mapper.Map<AppointmentDto>(appointment);
        }

        // 📌 UPDATE (SAFE VERSION)
        public async Task<AppointmentDto?> AppointmentUpdateAsync(int id, UpdateAppointmentDto dto)
        {
            var appointment = await _work.Appointments.GetByIdAsync(id);
            if (appointment == null)
                return null;

            // 🕒 update only safe fields
            appointment.AppointmentDate = dto.AppointmentDate;
            appointment.StartTime = dto.StartTime;
            appointment.EndTime = dto.EndTime;
            appointment.Status = dto.Status;

            // doctor change
            if (dto.DoctorId.HasValue)
            {
                var doctor = await _work.Doctors.GetByIdAsync(dto.DoctorId.Value);
                if (doctor != null)
                    appointment.DoctorId = doctor.Id;
            }

            // patient change (optional admin use)
            if (dto.PatientId.HasValue)
            {
                var patient = await _work.Patients.GetByIdAsync(dto.PatientId.Value);
                if (patient != null)
                    appointment.PatientId = patient.Id;
            }

            await _work.SaveAsync();

            return _mapper.Map<AppointmentDto>(appointment);
        }

        // 📌 DELETE
        public async Task<bool> AppointmentDeleteAsync(int id)
        {
            var appointment = await _work.Appointments.GetByIdAsync(id);
            if (appointment == null)
                return false;

            _work.Appointments.Delete(appointment);
            await _work.SaveAsync();

            return true;
        }

        public async Task<AppointmentDto> AppointmentCreateAsync(CreateAppointmentDto dto)
        {
            var doctor = await _work.Doctors.GetByIdAsync(dto.DoctorId);
            if (doctor == null)
                throw new Exception("Doctor not found");

            // ⛔ DOUBLE BOOKING CHECK (CRITICAL)
            var conflict = await _work.Appointments.Query()
                .AnyAsync(x =>
                    x.DoctorId == dto.DoctorId &&
                    x.AppointmentDate.Date == dto.AppointmentDate.Date &&
                    x.StartTime < dto.EndTime &&
                    x.EndTime > dto.StartTime
                );

            if (conflict)
                throw new Exception("This time slot is already booked");

            var appointment = new Appointment
            {
                DoctorId = dto.DoctorId,
                PatientId = dto.PatientId,
                AppointmentDate = dto.AppointmentDate,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                Status = AppointmentStatus.Pending
            };

            await _work.Appointments.AddAsync(appointment);
            await _work.SaveAsync();

            return _mapper.Map<AppointmentDto>(appointment);
        }
    }
}