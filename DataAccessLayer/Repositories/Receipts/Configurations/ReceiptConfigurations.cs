using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using static Dapper.SqlMapper;

namespace DataAccessLayer.Repositories.Receipts.Configurations
{
    internal class ReceiptConfigurations : IEntityTypeConfiguration<Receipt>
    {
        public void Configure(EntityTypeBuilder<Receipt> builder)
        {
            builder.HasOne(e => e.CreatedByNavigation)
                .WithMany(u => u.ReceiptCreatedByNavigations)
                .HasForeignKey(e => e.CreatedBy)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(e => e.ModifiedByNavigation)
                .WithMany(u => u.ReceiptModifiedByNavigations)
                .HasForeignKey(e => e.ModifiedBy)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasIndex(e => e.ReceiptDate, "IX_Receipts_Date").IsDescending();

            builder.HasIndex(e => new { e.PersonId, e.ReceiptDate }, "IX_Receipts_Person_Date").IsDescending(false, true);

            builder.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())");
            builder.Property(e => e.ModifiedAt).HasPrecision(0);
            builder.Property(e => e.Notes).HasMaxLength(1000);
            builder.Property(e => e.ReceiptDate).HasDefaultValueSql("(CONVERT([date],sysdatetime()))");
            builder.Property(e => e.ReceiptNumber)
                .HasMaxLength(50)
                .HasDefaultValue("R-000000");
            builder.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();
        }
    }
}
