using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.Receipts.Configurations
{
    internal class ReceiptConfigurations : IEntityTypeConfiguration<Receipt>
    {
        public void Configure(EntityTypeBuilder<Receipt> builder)
        {
            builder.HasKey(e => e.ReceiptId);
            builder.HasIndex(e => new { e.ReceiptDate, e.ReceiptType }, "IX_Receipts_Date_Type");

            builder.HasIndex(e => new { e.PersonId, e.ReceiptDate }, "IX_Receipts_Person_Date").IsDescending(false, true);

            builder.HasIndex(e => e.ReceiptNumber, "UQ_Receipts_Number").IsUnique();

            builder.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            builder.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())");
            builder.Property(e => e.Notes).HasMaxLength(1000);
            builder.Property(e => e.PaymentMethod).HasDefaultValue((byte)1);
            builder.Property(e => e.PersonNameSnapshot).HasMaxLength(150);
            builder.Property(e => e.PersonPhoneSnapshot).HasMaxLength(30);
            builder.Property(e => e.ReceiptDate).HasDefaultValueSql("(CONVERT([date],sysdatetime()))");
            builder.Property(e => e.ReceiptNumber).HasMaxLength(40);

            builder.HasOne(d => d.CreatedByNavigation).WithMany(p => p.Receipts)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Receipts_Users");

            builder.HasOne(d => d.Person).WithMany(p => p.Receipts)
                .HasForeignKey(d => d.PersonId)
                .HasConstraintName("FK_Receipts_People");
        }
    }
}

