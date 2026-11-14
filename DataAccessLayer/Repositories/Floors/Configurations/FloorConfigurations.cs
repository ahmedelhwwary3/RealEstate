using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.Floors.Configurations
{
    internal class FloorConfigurations : IEntityTypeConfiguration<Floor>
    {
        public void Configure(EntityTypeBuilder<Floor> builder)
        {
            builder.HasIndex(e => new { e.BuildingId, e.Status }, "IX_Floors_Building_Status");

            builder.HasIndex(e => new { e.BuildingId, e.FloorId }, "UQ_Floors_Building_FloorId").IsUnique();

            builder.HasIndex(e => new { e.BuildingId, e.FloorName }, "UX_Floors_Building_Name")
                .IsUnique()
                .HasFilter("([Status]<>(3))");

            builder.HasIndex(e => new { e.BuildingId, e.FloorNumber }, "UX_Floors_Building_Number")
                .IsUnique()
                .HasFilter("([Status]<>(3))");

            builder.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())");
            builder.Property(e => e.FloorName).HasMaxLength(100);
            builder.Property(e => e.Notes).HasMaxLength(500);
            builder.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();

            builder.HasOne(d => d.Building).WithMany(p => p.Floors)
                .HasForeignKey(d => d.BuildingId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Floors_Buildings");
        }
    }
}

