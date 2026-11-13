using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.PurchaseInvoices.Configurations
{
    internal class PurchaseInvoiceConfigurations : IEntityTypeConfiguration<PurchaseInvoice>
    {
        public void Configure(EntityTypeBuilder<PurchaseInvoice> builder)
        {
            builder.HasKey(e => e.PurchaseInvoiceId);
            builder.HasIndex(e => new { e.SupplierId, e.InvoiceDate }, "IX_PurchaseInvoices_Supplier_Date").IsDescending(false, true);

            builder.HasIndex(e => e.InvoiceNumber, "UQ_PurchaseInvoices_Number").IsUnique();

            builder.HasIndex(e => new { e.SupplierId, e.PurchaseInvoiceId }, "UQ_PurchaseInvoices_Supplier_Invoice").IsUnique();

            builder.HasIndex(e => new { e.SupplierId, e.SupplierInvoiceNumber }, "UX_PurchaseInvoices_SupplierInvoiceNumber")
                .IsUnique()
                .HasFilter("([SupplierInvoiceNumber] IS NOT NULL)");

            builder.Property(e => e.AdditionalCosts).HasColumnType("decimal(18, 2)");
            builder.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())");
            builder.Property(e => e.DiscountAmount).HasColumnType("decimal(18, 2)");
            builder.Property(e => e.InvoiceDate).HasDefaultValueSql("(CONVERT([date],sysdatetime()))");
            builder.Property(e => e.InvoiceNumber).HasMaxLength(40);
            builder.Property(e => e.Notes).HasMaxLength(1000);
            builder.Property(e => e.SubTotal).HasColumnType("decimal(18, 2)");
            builder.Property(e => e.SupplierInvoiceNumber).HasMaxLength(100);
            builder.Property(e => e.SupplierNameSnapshot).HasMaxLength(200);
            builder.Property(e => e.TotalAmount).HasColumnType("decimal(18, 2)");

            builder.HasOne(d => d.CreatedByNavigation).WithMany(p => p.PurchaseInvoices)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PurchaseInvoices_Users");

            builder.HasOne(d => d.Supplier).WithMany(p => p.PurchaseInvoices)
                .HasForeignKey(d => d.SupplierId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PurchaseInvoices_Suppliers");
        }
    }
}

