using MedicalServicePlatform.Modules.RC;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedicalServicePlatform.Configurations
{
       public class PrescriptionConfiguration : IEntityTypeConfiguration<Prescription>
       {
              public void Configure(EntityTypeBuilder<Prescription> builder)
              {
                     builder.ToTable("Prescriptions");

                     builder.HasKey(x => x.Id);

                     builder.Property(x => x.Description)
                         .IsRequired()
                         .HasMaxLength(500);

                     builder.Property(x => x.MedicationName)
                         .IsRequired()
                         .HasMaxLength(200);

                     builder.Property(x => x.Dosage)
                         .IsRequired()
                         .HasMaxLength(100);

                     builder.Property(x => x.Instructions)
                         .HasMaxLength(1000);

                     builder.Property(x => x.Quantity)
                         .IsRequired();

                     builder.Property(x => x.DurationDays)
                         .IsRequired();

                     builder.Property(x => x.RefillsAllowed)
                         .HasDefaultValue(0);

                     builder.Property(x => x.Status)
                         .HasConversion<string>() // 🔥 enum string kimi saxlanır
                         .HasMaxLength(50);

                     // =========================
                     // RELATIONS
                     // =========================

                     builder.HasOne(x => x.MedicalRecord)
                         .WithMany() // əgər MedicalRecord-da ICollection yoxdursa
                         .HasForeignKey(x => x.MedicalRecordId)
                         .OnDelete(DeleteBehavior.Cascade);

                     builder.HasOne(x => x.Doctor)
                         .WithMany()
                         .HasForeignKey(x => x.DoctorId)
                         .OnDelete(DeleteBehavior.Restrict);

                     // =========================
                     // INDEXES
                     // =========================

                     builder.HasIndex(x => x.MedicalRecordId);
                     builder.HasIndex(x => x.DoctorId);
              }
       }
}