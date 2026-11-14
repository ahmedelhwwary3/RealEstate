using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection.Emit;

namespace DataAccessLayer.Repositories.OtherIncomeCategories.Configurations
{
    internal class OtherIncomeCategoryConfigurations : IEntityTypeConfiguration<OtherIncomeCategory>
    {
        public void Configure(EntityTypeBuilder<OtherIncomeCategory> builder)
        {

            builder.HasIndex(e => e.Status, "IX_OtherIncomeCategories_Status");

            builder.HasIndex(e => e.CategoryName, "UX_OtherIncomeCategories_Name")
                .IsUnique()
                .HasFilter("([Status]<>(3))");

            builder.Property(e => e.CategoryName).HasMaxLength(100);
            builder.Property(e => e.Description).HasMaxLength(300);
        }
    }
}

