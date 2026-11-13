using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.FinancialReversals.Configurations
{
    internal class FinancialReversalConfigurations : IEntityTypeConfiguration<FinancialReversal>
    {
        public void Configure(EntityTypeBuilder<FinancialReversal> builder)
        {
            builder.HasKey(e => e.FinancialReversalId);
            builder.HasIndex(e => e.ReversalDate, "IX_FinancialReversals_Date").IsDescending();

            builder.HasIndex(e => e.ReversalNumber, "UQ_FinancialReversals_Number").IsUnique();

            builder.HasIndex(e => new { e.OriginalDocumentType, e.OriginalDocumentId }, "UQ_FinancialReversals_Original").IsUnique();

            builder.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())");
            builder.Property(e => e.OriginalDocumentNumber).HasMaxLength(40);
            builder.Property(e => e.Reason).HasMaxLength(1000);
            builder.Property(e => e.ReversalDate).HasDefaultValueSql("(CONVERT([date],sysdatetime()))");
            builder.Property(e => e.ReversalNumber).HasMaxLength(50);

            builder.HasOne(d => d.CreatedByNavigation).WithMany(p => p.FinancialReversals)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FinancialReversals_Users");
        }
    }
}

