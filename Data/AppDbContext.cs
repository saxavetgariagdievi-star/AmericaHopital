
using MedicalServicePlatform.Modules.AP;
using MedicalServicePlatform.Modules.BD;
using MedicalServicePlatform.Modules.Doctors;
using MedicalServicePlatform.Modules.DP;
using MedicalServicePlatform.Modules.HB;
using MedicalServicePlatform.Modules.IN;
using MedicalServicePlatform.Modules.PT;
using MedicalServicePlatform.Modules.PY;
using MedicalServicePlatform.Modules.RC;
using MedicalServicePlatform.Modules.RM;
using MedicalServicePlatform.Modules.SC;
using MedicalServicePlatform.Modules.SR;
using MedicalServicePlatform.Modules.TR;
using MedicalServicePlatform.Modules.Us;
using Microsoft.EntityFrameworkCore;

namespace MedicalServicePlatform.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<Prescription> Prescriptions { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Hospital> Hospitals { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<Surgery> Surgeries { get; set; }
        public DbSet<Treatment> Treatments { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<RefreshToken> Tokens { get; set; }
        public DbSet<Bed> Beds { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}