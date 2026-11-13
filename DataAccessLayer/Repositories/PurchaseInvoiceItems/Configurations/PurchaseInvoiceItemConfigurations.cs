using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.PurchaseInvoiceItems.Configurations
{
    internal class PurchaseInvoiceItemConfigurations : IEntityTypeConfiguration<PurchaseInvoiceItem>
    {
        public void Configure(EntityTypeBuilder<PurchaseInvoiceItem> builder)
        {
            builder.HasKey(e => e.PurchaseInvoiceItemId);
            builder.HasIndex(e => e.ItemId, "IX_PurchaseInvoiceItems_Item");

            builder.HasIndex(e => new { e.PurchaseInvoiceId, e.ItemId }, "UQ_PurchaseInvoiceItems_Invoice_Item").IsUnique();

            builder.HasIndex(e => new { e.PurchaseInvoiceId, e.PurchaseInvoiceItemId }, "UQ_PurchaseInvoiceItems_Invoice_Line").IsUnique();

            builder.Property(e => e.DiscountAmount).HasColumnType("decimal(18, 2)");
            builder.Property(e => e.ItemNameSnapshot).HasMaxLength(200);
            builder.Property(e => e.LineTotal).HasColumnType("decimal(18, 2)");
            builder.Property(e => e.Quantity).HasColumnType("decimal(18, 3)");
            builder.Property(e => e.UnitCost).HasColumnType("decimal(18, 4)");

            builder.HasOne(d => d.Item).WithMany(p => p.PurchaseInvoiceItems)
                .HasForeignKey(d => d.ItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PurchaseInvoiceItems_Items");

            builder.HasOne(d => d.PurchaseInvoice).WithMany(p => p.PurchaseInvoiceItems)
                .HasForeignKey(d => d.PurchaseInvoiceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PurchaseInvoiceItems_Invoices");
        }
    }
}

