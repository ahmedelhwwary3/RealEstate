using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.Receipts.Configurations
{
    internal class ReceiptConfigurations : IEntityTypeConfiguration<Receipt>
    {
        public void Configure(EntityTypeBuilder<Receipt> builder )
        {
            builder.HasIndex(e => e.ReceiptDate, "IX_Receipts_Date").IsDescending();

            builder.HasIndex(e => new { e.PersonId, e.ReceiptDate }, "IX_Receipts_Person_Date").IsDescending(false, true);

            builder.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())");
            builder.Property(e => e.ModifiedAt).HasPrecision(0);
            builder.Property(e => e.Notes).HasMaxLength(1000);
            builder.Property(e => e.ReceiptDate).HasDefaultValueSql("(CONVERT([date],sysdatetime()))");
            builder.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();

            builder.HasOne(d => d.CreatedByNavigation).WithMany(p => p.ReceiptCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Receipts_CreatedBy");

            builder.HasOne(d => d.ModifiedByNavigation).WithMany(p => p.ReceiptModifiedByNavigations)
                .HasForeignKey(d => d.ModifiedBy)
                .HasConstraintName("FK_Receipts_ModifiedBy");

            builder.HasOne(d => d.Person).WithMany(p => p.Receipts)
                .HasForeignKey(d => d.PersonId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Receipts_People");
        }
    }
}
