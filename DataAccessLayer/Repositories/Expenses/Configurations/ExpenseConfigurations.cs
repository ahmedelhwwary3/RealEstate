using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.Expenses.Configurations
{
    internal class ExpenseConfigurations : IEntityTypeConfiguration<Expense>
    {
        public void Configure(EntityTypeBuilder<Expense> builder)
        {
            builder.HasKey(e => e.ExpenseId);
            builder.HasIndex(e => new { e.BuildingId, e.ExpenseDate }, "IX_Expenses_Building_Date")
                .IsDescending(false, true)
                .HasFilter("([BuildingId] IS NOT NULL)");

            builder.HasIndex(e => e.ExpenseDate, "IX_Expenses_Date").IsDescending();

            builder.HasIndex(e => e.ExpenseNumber, "UQ_Expenses_Number").IsUnique();

            builder.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            builder.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())");
            builder.Property(e => e.Description).HasMaxLength(1000);
            builder.Property(e => e.ExpenseDate).HasDefaultValueSql("(CONVERT([date],sysdatetime()))");
            builder.Property(e => e.ExpenseNumber).HasMaxLength(40);

            builder.HasOne(d => d.Building).WithMany(p => p.Expenses)
                .HasForeignKey(d => d.BuildingId)
                .HasConstraintName("FK_Expenses_Buildings");

            builder.HasOne(d => d.CreatedByNavigation).WithMany(p => p.Expenses)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Expenses_Users");

            builder.HasOne(d => d.ExpenseCategory).WithMany(p => p.Expenses)
                .HasForeignKey(d => d.ExpenseCategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Expenses_Categories");
        }
    }
}

