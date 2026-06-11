
using MedicalServicePlatform.Modules.AP;
using MedicalServicePlatform.Modules.BD;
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
using MedicalServicePlatform.Modules.Us;
using MedicalServicePlatform.Repositories.Interfaces;

namespace MedicalServicePlatform.UnitOfWorks
{
    public interface IUnitOfWork : IDisposable
    {
        IGenericRepository<Doctor> Doctors { get; }
        IGenericRepository<Patient> Patients { get; }
        IGenericRepository<Appointment> Appointments { get; }
        IGenericRepository<MedicalRecord> MedicalRecords { get; }
        IGenericRepository<Payment> Payments { get; }
        IGenericRepository<Room> Rooms { get; }
        IGenericRepository<Bed> Beds { get; }
        IGenericRepository<Prescription> Prescriptions { get; }
        IGenericRepository<Department> Departments { get; }
        IGenericRepository<User> Users { get; }
        IGenericRepository<Hospital> Hospitals { get; }
        IGenericRepository<Invoice> Invoices { get; }
        IGenericRepository<LabTest> LabTests { get; }
        IGenericRepository<RefreshToken> Tokens { get; }
        IGenericRepository<LabResult> LabResults { get; }
        Task<int> SaveAsync();
        IQueryable<T> Query<T>() where T : class;

    }
}