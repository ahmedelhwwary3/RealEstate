using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.SupplierPayments.Configurations
{
    internal class SupplierPaymentConfigurations : IEntityTypeConfiguration<SupplierPayment>
    {
        public void Configure(EntityTypeBuilder<SupplierPayment> builder )
        {
            builder.HasIndex(e => new { e.PersonId, e.PaymentDate }, "IX_SupplierPayments_Person_Date").IsDescending(false, true);

            builder.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())");
            builder.Property(e => e.ModifiedAt).HasPrecision(0);
            builder.Property(e => e.Notes).HasMaxLength(1000);
            builder.Property(e => e.PaymentDate).HasDefaultValueSql("(CONVERT([date],sysdatetime()))");
            builder.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();

            builder.HasOne(d => d.CreatedByNavigation).WithMany(p => p.SupplierPaymentCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SupplierPayments_CreatedBy");

            builder.HasOne(d => d.ModifiedByNavigation).WithMany(p => p.SupplierPaymentModifiedByNavigations)
                .HasForeignKey(d => d.ModifiedBy)
                .HasConstraintName("FK_SupplierPayments_ModifiedBy");

            builder.HasOne(d => d.Person).WithMany(p => p.SupplierPayments)
                .HasForeignKey(d => d.PersonId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SupplierPayments_People");
        }
    }
}
