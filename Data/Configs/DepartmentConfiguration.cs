using MedicalServicePlatform.Modules.DP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedicalServicePlatform.Data.Configs
{

      public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
      {
            public void Configure(EntityTypeBuilder<Department> builder)
            {
                  builder.ToTable("Departments");

                  builder.HasKey(x => x.Id);

                  builder.Property(x => x.Name)
                         .IsRequired()
                         .HasMaxLength(100);

                  builder.Property(x => x.CreatedAt)
                         .HasDefaultValueSql("GETUTCDATE()");

                  builder.Property(x => x.UpdatedAt)
                         .IsRequired(false);

                  // 🔥 Hospital relation (SAFE)
                  builder.HasOne(x => x.Hospital)
                         .WithMany(x => x.Departments)
                         .HasForeignKey(x => x.HospitalId)
                         .OnDelete(DeleteBehavior.Restrict);

                  // 🔥 Doctor relation
                  builder.HasMany(x => x.Doctors)
                         .WithOne(x => x.Department)
                         .HasForeignKey(x => x.DepartmentId)
                         .OnDelete(DeleteBehavior.Restrict);
            }
      }
}