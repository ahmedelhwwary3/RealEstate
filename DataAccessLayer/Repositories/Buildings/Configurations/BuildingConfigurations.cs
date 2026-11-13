using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.Buildings.Configurations
{
    internal class BuildingConfigurations : IEntityTypeConfiguration<Building>
    {
        public void Configure(EntityTypeBuilder<Building> builder)
        {
            builder.HasKey(e => e.BuildingId);
            builder.HasIndex(e => e.BuildingName, "IX_Buildings_Name").HasFilter("([IsDeleted]=(0))");

            builder.HasIndex(e => new { e.ConstructionStatus, e.IsActive }, "IX_Buildings_Status").HasFilter("([IsDeleted]=(0))");

            builder.Property(e => e.Address).HasMaxLength(500);
            builder.Property(e => e.BuildingName).HasMaxLength(150);
            builder.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())");
            builder.Property(e => e.IsActive).HasDefaultValue(true);
            builder.Property(e => e.Notes).HasMaxLength(1000);
            builder.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();
        }
    }
}

