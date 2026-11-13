using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.PurchaseReturnItems.Configurations
{
    internal class PurchaseReturnItemConfigurations : IEntityTypeConfiguration<PurchaseReturnItem>
    {
        public void Configure(EntityTypeBuilder<PurchaseReturnItem> builder)
        {
            builder.HasKey(e => e.PurchaseReturnItemId);
            builder.HasIndex(e => e.ItemId, "IX_PurchaseReturnItems_Item");

            builder.HasIndex(e => new { e.PurchaseReturnId, e.PurchaseInvoiceItemId }, "UQ_PurchaseReturnItems_Return_InvoiceItem").IsUnique();

            builder.Property(e => e.LineTotal).HasColumnType("decimal(18, 2)");
            builder.Property(e => e.Quantity).HasColumnType("decimal(18, 3)");
            builder.Property(e => e.UnitCost).HasColumnType("decimal(18, 4)");

            builder.HasOne(d => d.Item).WithMany(p => p.PurchaseReturnItems)
                .HasForeignKey(d => d.ItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PurchaseReturnItems_Item");

            builder.HasOne(d => d.PurchaseReturn).WithMany(p => p.PurchaseReturnItems)
                .HasForeignKey(d => d.PurchaseReturnId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PurchaseReturnItems_Return");

            builder.HasOne(d => d.PurchaseInvoiceItem).WithMany(p => p.PurchaseReturnItems)
                .HasPrincipalKey(p => new { p.PurchaseInvoiceId, p.PurchaseInvoiceItemId })
                .HasForeignKey(d => new { d.PurchaseInvoiceId, d.PurchaseInvoiceItemId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PurchaseReturnItems_InvoiceLine");
        }
    }
}

