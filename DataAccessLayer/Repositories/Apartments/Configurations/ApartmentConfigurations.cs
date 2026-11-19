 
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.Apartment.Configurations
{
    internal class ApartmentConfigurations : IEntityTypeConfiguration<DataAccessLayer.Entities.Apartment>
    {
        public void Configure(EntityTypeBuilder<DataAccessLayer.Entities.Apartment> builder)
        {
            builder.HasIndex(e => new { e.BuildingId, e.ApartmentNumber }, "UQ_Apartments_Building_Number").IsUnique();

            builder.HasIndex(e => new { e.ApartmentId, e.BuildingId }, "UQ_Apartments_Id_Building").IsUnique();

            builder.Property(e => e.ApartmentNumber).HasMaxLength(30);
            builder.Property(e => e.Area).HasColumnType("decimal(10, 2)");
            builder.Property(e => e.BlockReason).HasMaxLength(500);
            builder.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())");
            builder.Property(e => e.IsActive).HasDefaultValue(true);
            builder.Property(e => e.ModifiedAt).HasPrecision(0);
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

            builder.HasOne(d => d.CreatedByNavigation).WithMany(p => p.ApartmentCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Apartments_CreatedBy");

            builder.HasOne(d => d.ModifiedByNavigation).WithMany(p => p.ApartmentModifiedByNavigations)
                .HasForeignKey(d => d.ModifiedBy)
                .HasConstraintName("FK_Apartments_ModifiedBy");
        }
    }
}
