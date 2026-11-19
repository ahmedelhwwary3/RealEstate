using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.PurchaseInvoices.Configurations
{
    internal class PurchaseInvoiceConfigurations : IEntityTypeConfiguration<PurchaseInvoice>
    {
        public void Configure(EntityTypeBuilder<PurchaseInvoice> builder )
        {
            builder.HasIndex(e => new { e.PersonId, e.InvoiceDate }, "IX_PurchaseInvoices_Person_Date").IsDescending(false, true);

            builder.HasIndex(e => new { e.PersonId, e.SupplierInvoiceNumber }, "UX_PurchaseInvoices_SupplierInvoiceNumber")
                .IsUnique()
                .HasFilter("([SupplierInvoiceNumber] IS NOT NULL)");

            builder.Property(e => e.AdditionalCosts).HasColumnType("decimal(18, 2)");
            builder.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())");
            builder.Property(e => e.DiscountAmount).HasColumnType("decimal(18, 2)");
            builder.Property(e => e.InvoiceDate).HasDefaultValueSql("(CONVERT([date],sysdatetime()))");
            builder.Property(e => e.ModifiedAt).HasPrecision(0);
            builder.Property(e => e.Notes).HasMaxLength(1000);
            builder.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();
            builder.Property(e => e.SupplierInvoiceNumber).HasMaxLength(100);

            builder.HasOne(d => d.CreatedByNavigation).WithMany(p => p.PurchaseInvoiceCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PurchaseInvoices_CreatedBy");

            builder.HasOne(d => d.ModifiedByNavigation).WithMany(p => p.PurchaseInvoiceModifiedByNavigations)
                .HasForeignKey(d => d.ModifiedBy)
                .HasConstraintName("FK_PurchaseInvoices_ModifiedBy");

            builder.HasOne(d => d.Person).WithMany(p => p.PurchaseInvoices)
                .HasForeignKey(d => d.PersonId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PurchaseInvoices_People");
        }
    }
}
