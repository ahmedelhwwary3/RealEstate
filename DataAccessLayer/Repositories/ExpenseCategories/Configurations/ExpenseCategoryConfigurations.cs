using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.ExpenseCategories.Configurations
{
    internal class ExpenseCategoryConfigurations : IEntityTypeConfiguration<ExpenseCategory>
    {
        public void Configure(EntityTypeBuilder<ExpenseCategory> builder)
        {
            builder.HasIndex(e => e.Status, "IX_ExpenseCategories_Status");

            builder.HasIndex(e => e.CategoryName, "UX_ExpenseCategories_Name")
                .IsUnique()
                .HasFilter("([Status]<>(3))");

            builder.Property(e => e.CategoryName).HasMaxLength(100);
            builder.Property(e => e.Description).HasMaxLength(300);
        }
    }
}

