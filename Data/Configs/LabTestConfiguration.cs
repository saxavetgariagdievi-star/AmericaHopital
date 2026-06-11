using MedicalServicePlatform.Modules.LB;
using MedicalServicePlatform.Modules.PT;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedicalServicePlatform.Data.Configs
{
    public class LabTestConfiguration : IEntityTypeConfiguration<LabTest>
    {
        public void Configure(EntityTypeBuilder<LabTest> builder)
        {
            builder.ToTable("LabTests");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.TestName)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.PatientId)
                .IsRequired();

            // 🔥 RELATION: Patient
            builder.HasOne(x => x.Patient)
                .WithMany()
                .HasForeignKey(x => x.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            // 🔥 RELATION: LabResults
            builder.HasMany(x => x.LabResults)
                .WithOne(x => x.LabTest)
                .HasForeignKey(x => x.LabTestId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}