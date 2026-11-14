using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.Apartments.Configurations
{
    internal class ApartmentConfigurations : IEntityTypeConfiguration<Apartment>
    {
        public void Configure(EntityTypeBuilder<Apartment> builder)
        {
            builder.HasIndex(e => new { e.BuildingId, e.FloorId }, "IX_Apartments_Building_Floor").HasFilter("([Status]<>(3))");

            builder.HasIndex(e => e.ConstructionStatus, "IX_Apartments_ConstructionStatus").HasFilter("([Status]<>(3))");

            builder.HasIndex(e => e.FinishingTypeId, "IX_Apartments_FinishingType").HasFilter("([Status]<>(3) AND [FinishingTypeId] IS NOT NULL)");

            builder.HasIndex(e => e.Status, "IX_Apartments_Status");

            builder.HasIndex(e => new { e.BuildingId, e.ApartmentNumber }, "UX_Apartments_Building_Number")
                .IsUnique()
                .HasFilter("([Status]<>(3))");

            builder.Property(e => e.ApartmentNumber).HasMaxLength(30);
            builder.Property(e => e.Area).HasColumnType("decimal(10, 2)");
            builder.Property(e => e.BlockReason).HasMaxLength(500);
            builder.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())");
            builder.Property(e => e.Notes).HasMaxLength(1000);
            builder.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();
            builder.Property(e => e.SuggestedRentPrice).HasColumnType("decimal(18, 2)");
            builder.Property(e => e.SuggestedSalePrice).HasColumnType("decimal(18, 2)");

            builder.HasOne(d => d.Building).WithMany(p => p.Apartments)
                .HasForeignKey(d => d.BuildingId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Apartments_Buildings");

            builder.HasOne(d => d.FinishingType).WithMany(p => p.Apartments)
                .HasForeignKey(d => d.FinishingTypeId)
                .HasConstraintName("FK_Apartments_FinishingTypes");

            builder.HasOne(d => d.Floor).WithMany(p => p.Apartments)
                .HasPrincipalKey(p => new { p.BuildingId, p.FloorId })
                .HasForeignKey(d => new { d.BuildingId, d.FloorId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Apartments_Floors");
        }
    }
}

