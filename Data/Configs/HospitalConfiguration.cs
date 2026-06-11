using MedicalServicePlatform.Modules.HB;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedicalServicePlatform.Data.Configs
{
    public class HospitalConfiguration : IEntityTypeConfiguration<Hospital>
    {
        public void Configure(EntityTypeBuilder<Hospital> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.HospitalName).IsRequired().HasMaxLength(100);
            builder.Property(x => x.Email).IsUnicode();
            builder.Property(x => x.Address).IsRequired().HasMaxLength(100);
            builder.Property(x => x.CreatedAt)
              .HasDefaultValueSql("GETUTCDATE()"); // 🔥 AUTO DATE

            builder.Property(x => x.UpdatedAt)
                   .IsRequired(false);
        }
    }
}