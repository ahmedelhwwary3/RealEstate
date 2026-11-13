using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.OtherIncomes.Configurations
{
    internal class OtherIncomeConfigurations : IEntityTypeConfiguration<OtherIncome>
    {
        public void Configure(EntityTypeBuilder<OtherIncome> builder)
        {
            builder.HasKey(e => e.OtherIncomeId);
            builder.HasIndex(e => new { e.BuildingId, e.IncomeDate }, "IX_OtherIncomes_Building_Date")
                .IsDescending(false, true)
                .HasFilter("([BuildingId] IS NOT NULL)");

            builder.HasIndex(e => e.IncomeDate, "IX_OtherIncomes_Date").IsDescending();

            builder.HasIndex(e => e.IncomeNumber, "UQ_OtherIncomes_Number").IsUnique();

            builder.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            builder.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())");
            builder.Property(e => e.Description).HasMaxLength(1000);
            builder.Property(e => e.IncomeDate).HasDefaultValueSql("(CONVERT([date],sysdatetime()))");
            builder.Property(e => e.IncomeNumber).HasMaxLength(40);

            builder.HasOne(d => d.Building).WithMany(p => p.OtherIncomes)
                .HasForeignKey(d => d.BuildingId)
                .HasConstraintName("FK_OtherIncomes_Buildings");

            builder.HasOne(d => d.CreatedByNavigation).WithMany(p => p.OtherIncomes)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OtherIncomes_Users");

            builder.HasOne(d => d.OtherIncomeCategory).WithMany(p => p.OtherIncomes)
                .HasForeignKey(d => d.OtherIncomeCategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OtherIncomes_Categories");
        }
    }
}

