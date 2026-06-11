using MedicalServicePlatform.Modules.RM;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedicalServicePlatform.Data.Configs
{
      public class RoomConfiguration : IEntityTypeConfiguration<Room>
      {
            public void Configure(EntityTypeBuilder<Room> entity)
            {
                  // =====================
                  // TABLE
                  // =====================
                  entity.ToTable("Rooms");

                  // =====================
                  // PRIMARY KEY
                  // =====================
                  entity.HasKey(x => x.Id);

                  // =====================
                  // PROPERTIES
                  // =====================
                  entity.Property(x => x.Name)
                        .IsRequired()
                        .HasMaxLength(130);

                  entity.Property(x => x.RoomNumber)
                        .IsRequired();

                  entity.Property(x => x.RoomStatus)
                        .HasConversion<string>()
                        .IsRequired();

                  entity.Property(x => x.Capacity)
                        .IsRequired();

                  // =====================
                  // RELATIONSHIP
                  // =====================
                  entity.HasMany(x => x.Beds)
                        .WithOne(x => x.Room)
                        .HasForeignKey(x => x.RoomId)
                        .OnDelete(DeleteBehavior.Cascade);

                  // =====================
                  // INDEXES (PERFORMANCE 🔥)
                  // =====================
                  entity.HasIndex(x => x.RoomNumber)
                        .IsUnique();

                  entity.HasIndex(x => x.RoomStatus);

                  // =====================
                  // AUDIT FIELDS
                  // =====================
                  entity.Property(x => x.CreatedAt)
                        .HasDefaultValueSql("CURRENT_TIMESTAMP");

                  entity.Property(x => x.UpdatedAt)
                        .HasDefaultValueSql("CURRENT_TIMESTAMP");
            }
      }
}