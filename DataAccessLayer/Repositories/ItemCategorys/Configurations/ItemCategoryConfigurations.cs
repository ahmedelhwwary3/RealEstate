using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.ItemCategorys.Configurations
{
    internal class ItemCategoryConfigurations : IEntityTypeConfiguration<ItemCategory>
    {
        public void Configure(EntityTypeBuilder<ItemCategory> builder)
        {
            builder.HasKey(e => e.ItemCategoryId);
            builder.HasIndex(e => e.CategoryName, "UX_ItemCategories_Name").IsUnique();

            builder.Property(e => e.CategoryName).HasMaxLength(100);
            builder.Property(e => e.Description).HasMaxLength(300);
            builder.Property(e => e.IsActive).HasDefaultValue(true);
        }
    }
}

