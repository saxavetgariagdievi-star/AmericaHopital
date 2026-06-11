using MedicalServicePlatform.Modules.Doctors;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedicalServicePlatform.Data.Configs
{
       public class DoctorConfiguration : IEntityTypeConfiguration<Doctor>
       {
              public void Configure(EntityTypeBuilder<Doctor> builder)
              {
                     // Primary Key
                     builder.HasKey(x => x.Id);

                     // Properties
                     builder.Property(x => x.FirstName)
                            .IsRequired()
                            .HasMaxLength(200);

                     builder.Property(x => x.DepartmentId)
                               .IsRequired();

                     builder.Property(x => x.LastName)
                            .IsRequired()
                            .HasMaxLength(200);

                     builder.Property(x => x.Biography)
                            .IsRequired()
                            .HasMaxLength(90);

                     builder.Property(x => x.Email)
                            .IsRequired()
                            .HasMaxLength(100);

                     builder.Property(x => x.Specialization)
                            .IsRequired()
                            .HasMaxLength(100);

                     builder.Property(x => x.ImgUrl)
                            .HasMaxLength(300);

                     builder.Property(x => x.CreatedAt)
                            .HasDefaultValueSql("GETUTCDATE()");

                     builder.Property(x => x.UpdatedAt)
                            .IsRequired(false);

                     // Relations
                     builder.HasMany(x => x.Appointments)
                            .WithOne(x => x.Doctor)
                            .HasForeignKey(x => x.DoctorId)
                            .OnDelete(DeleteBehavior.Cascade);
              }
       }
}