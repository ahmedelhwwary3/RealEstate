using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.SupplierPayments.Configurations
{
    internal class SupplierPaymentConfigurations : IEntityTypeConfiguration<SupplierPayment>
    {
        public void Configure(EntityTypeBuilder<SupplierPayment> builder)
        {
            builder.HasKey(e => e.SupplierPaymentId);
            builder.HasIndex(e => new { e.SupplierId, e.PaymentDate }, "IX_SupplierPayments_Supplier_Date").IsDescending(false, true);

            builder.HasIndex(e => e.PaymentNumber, "UQ_SupplierPayments_Number").IsUnique();

            builder.HasIndex(e => new { e.SupplierId, e.SupplierPaymentId }, "UQ_SupplierPayments_Supplier_Payment").IsUnique();

            builder.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            builder.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())");
            builder.Property(e => e.Notes).HasMaxLength(1000);
            builder.Property(e => e.PaymentDate).HasDefaultValueSql("(CONVERT([date],sysdatetime()))");
            builder.Property(e => e.PaymentNumber).HasMaxLength(40);

            builder.HasOne(d => d.CreatedByNavigation).WithMany(p => p.SupplierPayments)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SupplierPayments_Users");

            builder.HasOne(d => d.Supplier).WithMany(p => p.SupplierPayments)
                .HasForeignKey(d => d.SupplierId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SupplierPayments_Suppliers");
        }
    }
}

