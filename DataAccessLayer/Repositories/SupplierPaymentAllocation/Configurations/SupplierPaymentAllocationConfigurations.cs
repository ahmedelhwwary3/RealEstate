using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.SupplierPaymentAllocations.Configurations
{
    internal class SupplierPaymentAllocationConfigurations : IEntityTypeConfiguration<Entities.SupplierPaymentAllocation>
    {
        public void Configure(EntityTypeBuilder<Entities.SupplierPaymentAllocation> builder)
        {
            builder.HasIndex(e => e.PurchaseInvoiceId, "IX_SupplierPaymentAllocations_Invoice");

            builder.HasIndex(e => new { e.SupplierPaymentId, e.PurchaseInvoiceId }, "UQ_SupplierPaymentAllocations").IsUnique();

            builder.Property(e => e.Amount).HasColumnType("decimal(18, 2)");

            builder.HasOne(d => d.PurchaseInvoice).WithMany(p => p.SupplierPaymentAllocations)
                .HasForeignKey(d => d.PurchaseInvoiceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SupplierPaymentAllocations_Invoices");

            builder.HasOne(d => d.SupplierPayment).WithMany(p => p.SupplierPaymentAllocations)
                .HasForeignKey(d => d.SupplierPaymentId)
                .HasConstraintName("FK_SupplierPaymentAllocations_Payments");
        }
    }
}
