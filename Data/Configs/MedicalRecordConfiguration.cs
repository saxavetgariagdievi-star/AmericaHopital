using MedicalServicePlatform.Modules.MD;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedicalServicePlatform.Configurations
{
    public class MedicalRecordConfiguration : IEntityTypeConfiguration<MedicalRecord>
    {
        public void Configure(EntityTypeBuilder<MedicalRecord> builder)
        {
            builder.ToTable("MedicalRecords");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Notes)
                .HasMaxLength(2000);

            builder.Property(x => x.ImageUrl)
            .HasMaxLength(500);

            builder.Property(x => x.Diagnosis)
                .HasMaxLength(500);

            builder.Property(x => x.Symptoms)
                .HasMaxLength(10000);

            builder.Property(x => x.BloodPressure)
                .HasMaxLength(50);

            builder.Property(x => x.Status)
                .HasMaxLength(50)
                .HasDefaultValue("Active");

            builder.Property(x => x.VisitDate)
                .IsRequired();

            // =========================
            // RELATIONS
            // =========================

            builder.HasOne(x => x.Patient)
                .WithMany() // əgər Patient-də ICollection yoxdursa
                .HasForeignKey(x => x.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Doctor)
                .WithMany()
                .HasForeignKey(x => x.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            // =========================
            // INDEXES
            // =========================

            builder.HasIndex(x => x.PatientId);
            builder.HasIndex(x => x.DoctorId);
            builder.HasIndex(x => x.VisitDate);
        }
    }
}