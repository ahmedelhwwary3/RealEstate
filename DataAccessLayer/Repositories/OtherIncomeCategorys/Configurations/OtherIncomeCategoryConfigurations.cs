using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.OtherIncomeCategorys.Configurations
{
    internal class OtherIncomeCategoryConfigurations : IEntityTypeConfiguration<OtherIncomeCategory>
    {
        public void Configure(EntityTypeBuilder<OtherIncomeCategory> builder)
        {
            builder.HasKey(e => e.OtherIncomeCategoryId);
            builder.HasIndex(e => e.CategoryName, "UX_OtherIncomeCategories_Name").IsUnique();

            builder.Property(e => e.CategoryName).HasMaxLength(100);
            builder.Property(e => e.Description).HasMaxLength(300);
            builder.Property(e => e.IsActive).HasDefaultValue(true);
        }
    }
}

