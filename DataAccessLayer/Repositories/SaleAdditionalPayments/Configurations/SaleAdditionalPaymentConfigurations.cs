using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.SaleAdditionalPayments.Configurations
{
    internal class SaleAdditionalPaymentConfigurations : IEntityTypeConfiguration<SaleAdditionalPayment>
    {
        public void Configure(EntityTypeBuilder<SaleAdditionalPayment> builder)
        {
            builder.HasKey(e => e.SaleAdditionalPaymentId);
            builder.HasIndex(e => e.ReceiptId, "UQ_SaleAdditionalPayments_Receipt").IsUnique();

            builder.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            builder.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())");
            builder.Property(e => e.Notes).HasMaxLength(500);

            builder.HasOne(d => d.CreatedByNavigation).WithMany(p => p.SaleAdditionalPayments)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SaleAdditionalPayments_Users");

            builder.HasOne(d => d.Receipt).WithOne(p => p.SaleAdditionalPayment)
                .HasForeignKey<SaleAdditionalPayment>(d => d.ReceiptId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SaleAdditionalPayments_Receipts");

            builder.HasOne(d => d.SalesContract).WithMany(p => p.SaleAdditionalPayments)
                .HasForeignKey(d => d.SalesContractId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SaleAdditionalPayments_Contracts");
        }
    }
}

