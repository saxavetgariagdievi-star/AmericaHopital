using MedicalServicePlatform.Modules.BD;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedicalServicePlatform.Data.Configs
{
      public class BedConfiguration : IEntityTypeConfiguration<Bed>
      {
            public void Configure(EntityTypeBuilder<Bed> entity)
            {
                  // =====================
                  // TABLE
                  // =====================
                  entity.ToTable("Beds");

                  // =====================
                  // PRIMARY KEY
                  // =====================
                  entity.HasKey(x => x.Id);

                  // =====================
                  // PROPERTIES
                  // =====================
                  entity.Property(x => x.IsOccupied)
                        .IsRequired();

                  entity.Property(x => x.PatientId)
                        .IsRequired(false);

                  entity.Property(x => x.BedNumber)
                        .IsRequired()
                        .HasMaxLength(50);

                  // =====================
                  // RELATIONSHIP
                  // =====================
                  entity.HasOne(x => x.Room)
                        .WithMany(x => x.Beds)
                        .HasForeignKey(x => x.RoomId)
                        .OnDelete(DeleteBehavior.Cascade);

                  // =====================
                  // INDEX (PERFORMANCE 🔥)
                  // =====================
                  entity.HasIndex(x => x.RoomId);

                  entity.HasIndex(x => x.IsOccupied);

                  // =====================
                  // AUDIT (SAFE VERSION)
                  // =====================
                  entity.Property(x => x.CreatedAt)
                        .IsRequired();

                  entity.Property(x => x.UpdatedAt)
                        .IsRequired(false);
            }
      }
}