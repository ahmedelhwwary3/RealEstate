using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.FinishingTypes.Configurations
{
    internal class FinishingTypeConfigurations : IEntityTypeConfiguration<FinishingType>
    {
        public void Configure(EntityTypeBuilder<FinishingType> builder)
        {
            builder.HasKey(e => e.FinishingTypeId);
            builder.HasIndex(e => e.Name, "UX_FinishingTypes_Name").IsUnique();

            builder.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())");
            builder.Property(e => e.Description).HasMaxLength(300);
            builder.Property(e => e.IsActive).HasDefaultValue(true);
            builder.Property(e => e.Name).HasMaxLength(100);
        }
    }
}

