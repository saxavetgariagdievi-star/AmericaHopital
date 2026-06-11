using AutoMapper;
using MedicalServicePlatform.DTOs.AppointmentDtos;
using MedicalServicePlatform.DTOs.BadDtos;
using MedicalServicePlatform.DTOs.DepartDtos;
using MedicalServicePlatform.DTOs.DiagnosisDto;
using MedicalServicePlatform.DTOs.DoctorDtos;
using MedicalServicePlatform.DTOs.HospitalDtos;
using MedicalServicePlatform.DTOs.InvoiceDtos;
using MedicalServicePlatform.DTOs.LabResultDtos;
using MedicalServicePlatform.DTOs.LabTestDtos;
using MedicalServicePlatform.DTOs.MedicalRecordDtos;
using MedicalServicePlatform.DTOs.PatientDtos;
using MedicalServicePlatform.DTOs.PaymentDtos;
using MedicalServicePlatform.DTOs.PrescriptionDtos;
using MedicalServicePlatform.DTOs.RoomDtos;
using MedicalServicePlatform.DTOs.ServiceDtos;
using MedicalServicePlatform.DTOs.SurgeryDtos;
using MedicalServicePlatform.DTOs.TreatmenDtos;
using MedicalServicePlatform.DTOs.UserDtos;
using MedicalServicePlatform.Modules.AP;
using MedicalServicePlatform.Modules.BD;
using MedicalServicePlatform.Modules.DG;
using MedicalServicePlatform.Modules.Doctors;
using MedicalServicePlatform.Modules.DP;
using MedicalServicePlatform.Modules.HB;
using MedicalServicePlatform.Modules.IN;
using MedicalServicePlatform.Modules.Lab;
using MedicalServicePlatform.Modules.LB;
using MedicalServicePlatform.Modules.MD;
using MedicalServicePlatform.Modules.PT;
using MedicalServicePlatform.Modules.PY;
using MedicalServicePlatform.Modules.RC;
using MedicalServicePlatform.Modules.RM;
using MedicalServicePlatform.Modules.SC;
using MedicalServicePlatform.Modules.SR;
using MedicalServicePlatform.Modules.TR;
using MedicalServicePlatform.Modules.Us;

namespace MedicalServicePlatform.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // =========================
            // DOCTOR
            // =========================
            CreateMap<Doctor, DoctorDto>()
                .ForMember(dest => dest.DepartmentName,
                    opt => opt.MapFrom(src =>
                        src.Department != null
                            ? src.Department.Name
                            : "N/A"));

            CreateMap<CreateDoctorDto, Doctor>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Department, opt => opt.Ignore());

            CreateMap<UpdateDoctorDto, Doctor>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Department, opt => opt.Ignore())
                .ForAllMembers(opt =>
                    opt.Condition((src, dest, srcMember) => srcMember != null));

            // =========================
            // PATIENT
            // =========================
            CreateMap<Patient, PatientDto>();
            CreateMap<CreatePatientDto, Patient>();
            CreateMap<UpdatePatientDto, Patient>();

            // =========================
            // BED
            // =========================
            CreateMap<Bed, BedDto>();
            CreateMap<CreateBedDto, Bed>();
            CreateMap<UpdateBedDto, Bed>();

            // =========================
            // ROOM (🔥 FIXED)
            // =========================
            CreateMap<Room, RoomDto>()
                .ForMember(dest => dest.Status,
                    opt => opt.MapFrom(src => src.RoomStatus))
                .ForMember(dest => dest.Beds,
                    opt => opt.MapFrom(src => src.Beds)); // 🔥 important

            CreateMap<CreateRoomDto, Room>()
                .ForMember(dest => dest.RoomStatus,
                    opt => opt.MapFrom(src => src.Status));

            CreateMap<UpdateRoomDto, Room>()
                .ForMember(dest => dest.RoomStatus,
                    opt => opt.MapFrom(src => src.Status));

            // =========================
            // APPOINTMENT (SAFE VERSION)
            // =========================
            CreateMap<Appointment, AppointmentDto>()
                .ForMember(dest => dest.DoctorName,
                    opt => opt.MapFrom(src =>
                        src.Doctor != null
                            ? src.Doctor.FirstName + " " + src.Doctor.LastName
                            : "N/A"))
                .ForMember(dest => dest.PatientName,
                    opt => opt.MapFrom(src =>
                        src.Patient != null
                            ? src.Patient.FirstName + " " + src.Patient.LastName
                            : "N/A"));

            CreateMap<CreateAppointmentDto, Appointment>();

            CreateMap<UpdateAppointmentDto, Appointment>()
                .ForAllMembers(opt =>
                    opt.Condition((src, dest, srcMember) => srcMember != null));

            // =========================
            // DEPARTMENT (🔥 FIXED)
            // =========================
            CreateMap<Department, DepartmentDto>()
                .ForMember(dest => dest.HospitalName,
                    opt => opt.MapFrom(src =>
                        src.Hospital != null
                            ? src.Hospital.HospitalName
                            : "N/A"));

            CreateMap<CreateDepartmentDto, Department>();   // 🔥 FIX
            CreateMap<UpdateDepartmentDto, Department>();   // 🔥 FIX

            // =========================
            // OTHERS (unchanged)
            // =========================
            CreateMap<Hospital, HospitalDto>();
            CreateMap<CreateHospitalDto, Hospital>();
            CreateMap<UpdateHospitalDto, Hospital>();

            CreateMap<Invoice, InvoiceDto>();
            CreateMap<CreateInvoiceDto, Invoice>();

            // LabResult //
            CreateMap<LabResult, LabResultDto>();

            CreateMap<CreateLabResultDto, LabResult>();

            CreateMap<UpdateLabResultDto, LabResult>()
                .ForAllMembers(opt =>
                    opt.Condition((src, dest, srcMember) => srcMember != null));

            // LabTest //

            CreateMap<LabTest, LabTestDto>()
     .ForMember(dest => dest.PatientName,
         opt => opt.MapFrom(src =>
             src.Patient != null
                 ? src.Patient.FirstName + " " + src.Patient.LastName
                 : "N/A"));

            CreateMap<CreateLabTestDto, LabTest>();

            CreateMap<LabResult, LabResultDto>();

            // MedicalRecord //

            CreateMap<MedicalRecord, MedicalRecordDto>()
              .ForMember(dest => dest.PatientName,
               opt => opt.MapFrom(src =>
                 src.Patient != null
                ? src.Patient.FirstName + " " + src.Patient.LastName
                : null));

            CreateMap<CreateMedicalRecordDto, MedicalRecord>();
            CreateMap<UpdateMedicalRecordDto, MedicalRecord>()
                .ForAllMembers(opt =>
                {
                    opt.Condition((src, dest, srcMember) => srcMember != null);
                });

            CreateMap<Service, ServiceDto>();
            CreateMap<CreateServiceDto, Service>();

            CreateMap<Surgery, SurgeryDto>();
            CreateMap<CreateSurgeryDto, Surgery>();
            CreateMap<UpdateSurgeryDto, Surgery>();

            CreateMap<Treatment, TreatmentDto>();
            CreateMap<CreateTreatment, Treatment>();

            // User //

            CreateMap<User, MeDto>()
            .ForMember(dest => dest.Role,
                       opt => opt.MapFrom(src => src.Role.ToString()));
            CreateMap<User, UserDto>();
            CreateMap<RegisterUserDto, User>()
           .ForMember(dest => dest.PasswordHash, opt => opt.Ignore());


            CreateMap<Payment, PaymentDto>();
            CreateMap<CreatePaymentDto, Payment>();

            CreateMap<Prescription, PrescriptionDto>();
            CreateMap<CreatePrescriptionDto, Prescription>();

            CreateMap<Diagnosis, DiagnosisDto>();
            CreateMap<CreateDiagnosisDto, Diagnosis>();
        }
    }
}