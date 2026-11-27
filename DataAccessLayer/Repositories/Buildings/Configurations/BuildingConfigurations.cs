using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.Building.Configurations
{
    internal class BuildingConfigurations : IEntityTypeConfiguration<Entities.Building>
    {
        public void Configure(EntityTypeBuilder<Entities.Building> builder)
        {
            builder.HasIndex(e => e.BuildingName, "UQ_Buildings_Name").IsUnique();

            builder.Property(e => e.Address).HasMaxLength(500);
            builder.Property(e => e.BuildingName).HasMaxLength(150);
            builder.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())");
            builder.Property(e => e.IsActive).HasDefaultValue(true);
            builder.Property(e => e.ModifiedAt).HasPrecision(0);
            builder.Property(e => e.Notes).HasMaxLength(1000);
            builder.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();

            builder.HasOne(d => d.CreatedByNavigation).WithMany(p => p.BuildingCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Buildings_CreatedBy");

            builder.HasOne(d => d.ModifiedByNavigation).WithMany(p => p.BuildingModifiedByNavigations)
                .HasForeignKey(d => d.ModifiedBy)
                .HasConstraintName("FK_Buildings_ModifiedBy");

            builder.Property(b => b.ConstructionDate)
                   .HasColumnType("date")
                   .IsRequired();
        }
    }
}
