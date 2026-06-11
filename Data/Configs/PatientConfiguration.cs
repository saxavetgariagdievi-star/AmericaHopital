using MedicalServicePlatform.Modules.PT;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedicalServicePlatform.Data.Configs
{
       public class PatientConfiguration : IEntityTypeConfiguration<Patient>
       {
              public void Configure(EntityTypeBuilder<Patient> builder)
              {
                     // Primary Key
                     builder.HasKey(x => x.Id);

                     // Properties
                     builder.Property(x => x.FirstName)
                            .IsRequired()
                            .HasMaxLength(100);

                     builder.Property(x => x.LastName)
                            .IsRequired()
                            .HasMaxLength(100);

                     builder.Property(x => x.PersonNumber)
                            .IsRequired()
                            .HasMaxLength(50);

                     builder.Property(x => x.Phone)
                     .IsRequired().HasMaxLength(20);

                     builder.Property(x => x.Gender)
                            .IsRequired()
                            .HasMaxLength(10);

                     builder.Property(x => x.ImgUrl)
                            .HasMaxLength(300);

                     builder.Property(x => x.BirthDate)
                            .IsRequired();

                     builder.Property(x => x.CreatedAt)
                            .HasDefaultValueSql("GETUTCDATE()");

                     builder.Property(x => x.UpdatedAt)
                            .IsRequired(false);

                     // Relations
                     builder.HasMany(x => x.Appointments)
                            .WithOne(x => x.Patient)
                            .HasForeignKey(x => x.PatientId)
                            .OnDelete(DeleteBehavior.Cascade);
              }
       }
}