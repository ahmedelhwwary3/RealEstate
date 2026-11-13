using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.UnitsOfMeasure.Configurations
{
    internal class UnitOfMeasureConfigurations : IEntityTypeConfiguration<UnitOfMeasure>
    {
        public void Configure(EntityTypeBuilder<UnitOfMeasure> builder)
        {
            builder.HasKey(e => e.UnitId);

            builder.ToTable("UnitsOfMeasure");

            builder.HasIndex(e => e.UnitName, "UX_UnitsOfMeasure_Name").IsUnique();

            builder.Property(e => e.UnitName).HasMaxLength(50);
            builder.Property(e => e.UnitSymbol).HasMaxLength(20);
        }
    }
}

