using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.Expense.Configurations
{
    internal class ExpenseConfigurations : IEntityTypeConfiguration<DataAccessLayer.Entities.Expense>
    {
        public void Configure(EntityTypeBuilder<DataAccessLayer.Entities.Expense> builder )
        {
            builder.HasIndex(e => e.ApartmentId, "IX_Expenses_Apartment").HasFilter("([ApartmentId] IS NOT NULL)");

            builder.HasIndex(e => new { e.BuildingId, e.ExpenseDate }, "IX_Expenses_Building_Date").IsDescending(false, true);

            builder.HasIndex(e => new { e.ExpenseDate, e.Category }, "IX_Expenses_Date").IsDescending(true, false);

            builder.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            builder.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())");
            builder.Property(e => e.Description).HasMaxLength(1000);
            builder.Property(e => e.ExpenseDate).HasDefaultValueSql("(CONVERT([date],sysdatetime()))");
            builder.Property(e => e.ModifiedAt).HasPrecision(0);
            builder.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();

            builder.HasOne(d => d.Building).WithMany(p => p.Expenses)
                .HasForeignKey(d => d.BuildingId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Expenses_Buildings");

            builder.HasOne(d => d.CreatedByNavigation).WithMany(p => p.ExpenseCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Expenses_CreatedBy");

            builder.HasOne(d => d.ModifiedByNavigation).WithMany(p => p.ExpenseModifiedByNavigations)
                .HasForeignKey(d => d.ModifiedBy)
                .HasConstraintName("FK_Expenses_ModifiedBy");

            builder.HasOne(d => d.Apartment).WithMany(p => p.Expenses)
                .HasPrincipalKey(p => new { p.ApartmentId, p.BuildingId })
                .HasForeignKey(d => new { d.ApartmentId, d.BuildingId })
                .HasConstraintName("FK_Expenses_Apartments");
        }
    }
}
