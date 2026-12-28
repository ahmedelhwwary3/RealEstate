using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using static Dapper.SqlMapper;

namespace DataAccessLayer.Repositories.Building.Configurations
{
    internal class BuildingConfigurations : IEntityTypeConfiguration<Entities.Building>
    {
        public void Configure(EntityTypeBuilder<Entities.Building> builder )
        {
            builder.HasOne(e => e.CreatedByNavigation)
                .WithMany(e => e.BuildingCreatedByNavigations)
                .HasForeignKey(e => e.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(e => e.ModifiedByNavigation)
             .WithMany(e => e.BuildingModifiedByNavigations)
             .HasForeignKey(e => e.ModifiedBy)
             .OnDelete(DeleteBehavior.SetNull);

            builder.HasMany(e => e.Expenses)
             .WithOne(e => e.Building)
             .HasForeignKey(e => e.BuildingId)
             .OnDelete(DeleteBehavior.SetNull);

            builder.HasMany(e => e.MaterialIssues)
                 .WithOne(e => e.Building)
                 .HasForeignKey(e => e.BuildingId)
                 .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(e => e.BuildingName, "UQ_Buildings_Name").IsUnique();

            builder.Property(e => e.Address).HasMaxLength(500);
            builder.Property(e => e.BuildingName).HasMaxLength(150);
            builder.Property(e => e.ConstructionDate).HasDefaultValueSql("(CONVERT([date],getdate()))");
            builder.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())");
            builder.Property(e => e.FloorsCount).HasDefaultValue((byte)1);
            builder.Property(e => e.IsActive).HasDefaultValue(true);
            builder.Property(e => e.ModifiedAt).HasPrecision(0);
            builder.Property(e => e.Notes).HasMaxLength(1000);
            builder.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();
        }
    }
}
