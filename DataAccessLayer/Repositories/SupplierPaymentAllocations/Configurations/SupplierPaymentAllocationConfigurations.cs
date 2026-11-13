using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.SupplierPaymentAllocations.Configurations
{
    internal class SupplierPaymentAllocationConfigurations : IEntityTypeConfiguration<SupplierPaymentAllocation>
    {
        public void Configure(EntityTypeBuilder<SupplierPaymentAllocation> builder)
        {
            builder.HasKey(e => e.SupplierPaymentAllocationId);
            builder.HasIndex(e => e.PurchaseInvoiceId, "IX_SupplierPaymentAllocations_Invoice");

            builder.HasIndex(e => new { e.SupplierPaymentId, e.PurchaseInvoiceId }, "UQ_SupplierPaymentAllocations_Payment_Invoice").IsUnique();

            builder.Property(e => e.AllocatedAmount).HasColumnType("decimal(18, 2)");

            builder.HasOne(d => d.PurchaseInvoice).WithMany(p => p.SupplierPaymentAllocations)
                .HasPrincipalKey(p => new { p.SupplierId, p.PurchaseInvoiceId })
                .HasForeignKey(d => new { d.SupplierId, d.PurchaseInvoiceId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SupplierPaymentAllocations_Invoice");

            builder.HasOne(d => d.SupplierPayment).WithMany(p => p.SupplierPaymentAllocations)
                .HasPrincipalKey(p => new { p.SupplierId, p.SupplierPaymentId })
                .HasForeignKey(d => new { d.SupplierId, d.SupplierPaymentId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SupplierPaymentAllocations_Payment");
        }
    }
}

