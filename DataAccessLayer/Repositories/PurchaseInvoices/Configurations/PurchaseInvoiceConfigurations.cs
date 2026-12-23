using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection.Emit;
using static Dapper.SqlMapper;

namespace DataAccessLayer.Repositories.PurchaseInvoices.Configurations
{
    internal class PurchaseInvoiceConfigurations : IEntityTypeConfiguration<PurchaseInvoice>
    {
        public void Configure(EntityTypeBuilder<PurchaseInvoice> builder)
        {
            builder.HasIndex(e => new { e.PersonId, e.InvoiceDate }, "IX_PurchaseInvoices_Person_Date").IsDescending(false, true);

            builder.HasIndex(e => new { e.PersonId, e.SupplierInvoiceNumber }, "UX_PurchaseInvoices_SupplierInvoiceNumber").IsUnique();

            builder.HasOne(e => e.CreatedByNavigation)
                .WithMany(u => u.PurchaseInvoiceCreatedByNavigations)
                .HasForeignKey(e => e.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Property(e => e.AdditionalCosts).HasColumnType("decimal(18, 2)");
            builder.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())");
            builder.Property(e => e.DiscountAmount).HasColumnType("decimal(18, 2)");
            builder.Property(e => e.InvoiceDate).HasDefaultValueSql("(CONVERT([date],sysdatetime()))");
            builder.Property(e => e.Notes).HasMaxLength(1000);
            builder.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();
            builder.Property(e => e.SupplierInvoiceNumber).HasMaxLength(100);
        }
    }
}
