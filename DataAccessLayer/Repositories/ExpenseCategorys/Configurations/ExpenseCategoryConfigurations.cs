using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.ExpenseCategorys.Configurations
{
    internal class ExpenseCategoryConfigurations : IEntityTypeConfiguration<ExpenseCategory>
    {
        public void Configure(EntityTypeBuilder<ExpenseCategory> builder)
        {
            builder.HasKey(e => e.ExpenseCategoryId);
            builder.HasIndex(e => e.CategoryName, "UX_ExpenseCategories_Name").IsUnique();

            builder.Property(e => e.CategoryName).HasMaxLength(100);
            builder.Property(e => e.Description).HasMaxLength(300);
            builder.Property(e => e.IsActive).HasDefaultValue(true);
        }
    }
}

