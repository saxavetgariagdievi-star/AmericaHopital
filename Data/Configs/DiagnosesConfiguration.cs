using MedicalServicePlatform.Modules.DG;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedicalServicePlatform.Data.Configs
{
    public class DiagnosesConfiguration : IEntityTypeConfiguration<Diagnosis>
    {
        public void Configure(EntityTypeBuilder<Diagnosis> entity)
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Description).IsRequired()
            .HasMaxLength(15000);

            entity.HasOne(x => x.MedicalRecord)
            .WithMany()
            .HasForeignKey(x => x.MedicalRecordId)
            .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(x => x.MedicalRecordId);
        }
    }
}