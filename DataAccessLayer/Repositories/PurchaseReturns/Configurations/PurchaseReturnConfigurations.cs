using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.PurchaseReturns.Configurations
{
    internal class PurchaseReturnConfigurations : IEntityTypeConfiguration<PurchaseReturn>
    {
        public void Configure(EntityTypeBuilder<PurchaseReturn> builder)
        {
            builder.HasKey(e => e.PurchaseReturnId);
            builder.HasIndex(e => e.PurchaseInvoiceId, "IX_PurchaseReturns_Invoice");

            builder.HasIndex(e => e.ReturnNumber, "UQ_PurchaseReturns_Number").IsUnique();

            builder.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())");
            builder.Property(e => e.Notes).HasMaxLength(1000);
            builder.Property(e => e.ReturnDate).HasDefaultValueSql("(CONVERT([date],sysdatetime()))");
            builder.Property(e => e.ReturnNumber).HasMaxLength(40);
            builder.Property(e => e.TotalAmount).HasColumnType("decimal(18, 2)");

            builder.HasOne(d => d.CreatedByNavigation).WithMany(p => p.PurchaseReturns)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PurchaseReturns_Users");

            builder.HasOne(d => d.PurchaseInvoice).WithMany(p => p.PurchaseReturns)
                .HasPrincipalKey(p => new { p.SupplierId, p.PurchaseInvoiceId })
                .HasForeignKey(d => new { d.SupplierId, d.PurchaseInvoiceId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PurchaseReturns_InvoiceSupplier");
        }
    }
}

