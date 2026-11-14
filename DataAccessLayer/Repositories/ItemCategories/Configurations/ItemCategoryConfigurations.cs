using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.ItemCategories.Configurations
{
    internal class ItemCategoryConfigurations : IEntityTypeConfiguration<ItemCategory>
    {
        public void Configure(EntityTypeBuilder<ItemCategory> builder)
        {
            builder.HasIndex(e => e.Status, "IX_ItemCategories_Status");

            builder.HasIndex(e => e.CategoryName, "UX_ItemCategories_Name")
                .IsUnique()
                .HasFilter("([Status]<>(3))");

            builder.Property(e => e.CategoryName).HasMaxLength(100);
            builder.Property(e => e.Description).HasMaxLength(300);
            builder.Property(e => e.Status).HasDefaultValue((byte)1);
        }
    }
}

