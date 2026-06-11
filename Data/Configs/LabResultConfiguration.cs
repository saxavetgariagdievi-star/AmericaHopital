using MedicalServicePlatform.Modules.Lab;
using MedicalServicePlatform.Modules.LB;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedicalServicePlatform.Data.Configs
{
    public class LabResultConfiguration : IEntityTypeConfiguration<LabResult>
    {
        public void Configure(EntityTypeBuilder<LabResult> builder)
        {
            builder.ToTable("LabResults");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Result)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.Unit)
                .HasMaxLength(50);

            builder.Property(x => x.ReferenceRange)
                .HasMaxLength(100);

            builder.Property(x => x.IsAbnormal)
                .HasDefaultValue(false);

            builder.Property(x => x.LabTestId)
                .IsRequired();

            // 🔥 RELATION: LabTest
            builder.HasOne(x => x.LabTest)
                .WithMany(x => x.LabResults)
                .HasForeignKey(x => x.LabTestId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}