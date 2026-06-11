using System.Threading.Tasks;
using MedicalServicePlatform.Data;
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
using MedicalServicePlatform.Repositories;
using MedicalServicePlatform.Repositories.Interfaces;

namespace MedicalServicePlatform.UnitOfWorks
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            Beds = new GenericRepository<Bed>(context);
            Patients = new GenericRepository<Patient>(context);
            Appointments = new GenericRepository<Appointment>(context);
            MedicalRecords = new GenericRepository<MedicalRecord>(context);
            Payments = new GenericRepository<Payment>(context);
            Rooms = new GenericRepository<Room>(context);
            Prescriptions = new GenericRepository<Prescription>(context);
            Departments = new GenericRepository<Department>(context);
            Users = new GenericRepository<User>(context);
            Invoices = new GenericRepository<Invoice>(context);
            Doctors = new GenericRepository<Doctor>(context);
            Hospitals = new GenericRepository<Hospital>(context);
            LabTests = new GenericRepository<LabTest>(context);
            LabResults = new GenericRepository<LabResult>(context);
            Tokens = new GenericRepository<RefreshToken>(context);


        }

        public IGenericRepository<Doctor> Doctors { get; }

        public IGenericRepository<Patient> Patients { get; }

        public IGenericRepository<Appointment> Appointments { get; }

        public IGenericRepository<MedicalRecord> MedicalRecords { get; }

        public IGenericRepository<Payment> Payments { get; }

        public IGenericRepository<Room> Rooms { get; }

        public IGenericRepository<Bed> Beds { get; }

        public IGenericRepository<Prescription> Prescriptions { get; }

        public IGenericRepository<Department> Departments { get; }

        public IGenericRepository<User> Users { get; }

        public IGenericRepository<Invoice> Invoices { get; }

        public IGenericRepository<Hospital> Hospitals { get; }

        public IGenericRepository<LabTest> LabTests { get; }

        public IGenericRepository<LabResult> LabResults { get; }

        public IGenericRepository<RefreshToken> Tokens { get; }

        public void Dispose()
        => _context.Dispose();

        public IQueryable<T> Query<T>() where T : class
        => _context.Set<T>().AsQueryable();

        public async Task<int> SaveAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
