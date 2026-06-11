using MedicalServicePlatform.Modules.IN;
using MedicalServicePlatform.Modules.PY;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedicalServicePlatform.Data.Config
{
      public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
      {
            public void Configure(EntityTypeBuilder<Payment> builder)
            {
                  builder.ToTable("Payments");

                  builder.HasKey(x => x.Id);

                  builder.Property(x => x.Amount)
                      .IsRequired()
                      .HasColumnType("decimal(18,2)");

                  builder.Property(x => x.PaymentDate)
                      .IsRequired();

                  builder.Property(x => x.Status)
                      .IsRequired();

                  builder.Property(x => x.Method)
                      .IsRequired();

                  // 🔗 RELATION: Payment → Invoice
                  builder.HasOne(x => x.Invoice)
                      .WithMany(x => x.Payments)
                      .HasForeignKey(x => x.InvoiceId)
                      .OnDelete(DeleteBehavior.Cascade);
            }
      }
}