using MedicalServicePlatform.Modules.Us;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedicalServicePlatform.Configurations
{
    public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
    {
        public void Configure(EntityTypeBuilder<RefreshToken> builder)
        {
            builder.Property(x => x.Token)
                .IsRequired();

            builder.HasIndex(x => x.Token)
                .IsUnique(); // 🔥 security üçün vacib

            builder.Property(x => x.Expires)
                .IsRequired();

            builder.Property(x => x.IsRevoked)
                .HasDefaultValue(false);
        }
    }
}