using MedicalServicePlatform.Modules.AP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedicalServicePlatform.Data.Configs
{
       public class AppointmentsConfiguration : IEntityTypeConfiguration<Appointment>
       {
              public void Configure(EntityTypeBuilder<Appointment> builder)
              {
                     // 📌 Table name
                     builder.ToTable("Appointments");

                     // 🔑 Primary Key
                     builder.HasKey(x => x.Id);

                     // 📅 REQUIRED FIELDS
                     builder.Property(x => x.AppointmentDate)
                            .IsRequired();

                     builder.Property(x => x.StartTime)
                            .IsRequired();

                     builder.Property(x => x.EndTime)
                            .IsRequired();

                     // 🧠 ENUM → INT
                     builder.Property(x => x.Status)
                            .HasConversion<int>()
                            .IsRequired();

                     // 🕒 CreatedAt default
                     builder.Property(x => x.CreatedAt)
                            .HasDefaultValueSql("GETUTCDATE()");

                     // 🔗 RELATION: Patient
                     builder.HasOne(x => x.Patient)
                            .WithMany(x => x.Appointments)
                            .HasForeignKey(x => x.PatientId)
                            .OnDelete(DeleteBehavior.Restrict);

                     // 🔗 RELATION: Doctor
                     builder.HasOne(x => x.Doctor)
                            .WithMany(x => x.Appointments)
                            .HasForeignKey(x => x.DoctorId)
                            .OnDelete(DeleteBehavior.Restrict);

                     // ⚡ INDEXES (performance üçün çox vacib)
                     builder.HasIndex(x => x.DoctorId);
                     builder.HasIndex(x => x.PatientId);
                     builder.HasIndex(x => x.AppointmentDate);
                     builder.HasIndex(x => x.Status);

                     // 🚫 optional business rule (DB level safety)
                     builder.HasIndex(x => new { x.DoctorId, x.AppointmentDate, x.StartTime })
                            .IsUnique(false);
              }
       }
}