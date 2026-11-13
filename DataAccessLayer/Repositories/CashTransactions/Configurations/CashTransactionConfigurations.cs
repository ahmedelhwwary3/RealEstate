using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.CashTransactions.Configurations
{
    internal class CashTransactionConfigurations : IEntityTypeConfiguration<CashTransaction>
    {
        public void Configure(EntityTypeBuilder<CashTransaction> builder)
        {
            builder.HasKey(e => e.CashTransactionId);
            builder.HasIndex(e => new { e.TransactionDate, e.Direction }, "IX_CashTransactions_Date_Direction");

            builder.HasIndex(e => new { e.SourceType, e.SourceDocumentId }, "UX_CashTransactions_Source").IsUnique();

            builder.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            builder.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())");
            builder.Property(e => e.SourceDocumentNumber).HasMaxLength(40);
        }
    }
}

