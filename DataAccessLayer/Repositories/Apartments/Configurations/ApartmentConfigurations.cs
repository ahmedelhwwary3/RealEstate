 
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using static Dapper.SqlMapper;

namespace DataAccessLayer.Repositories.Apartment.Configurations
{
    internal class ApartmentConfigurations : IEntityTypeConfiguration< Entities.Apartment>
    {
        public void Configure(EntityTypeBuilder< Entities.Apartment> builder )
        {

            builder.HasOne(e => e.CreatedByNavigation)
                .WithMany(e => e.ApartmentCreatedByNavigations)
                .HasForeignKey(e=>e.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(e => e.ModifiedByNavigation)
            .WithMany(e => e.ApartmentModifiedByNavigations)
            .HasForeignKey(e => e.ModifiedBy)
            .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(e => e.Building)
            .WithMany(e => e.Apartments)
            .HasForeignKey(e => e.BuildingId)
            .OnDelete(DeleteBehavior.SetNull);

            builder.HasMany(e => e.Expenses)
             .WithOne(e => e.Apartment)
             .HasForeignKey(e => e.ApartmentId)
             .OnDelete(DeleteBehavior.SetNull);

            builder.HasMany(e => e.ReceiptAllocations)
            .WithOne(e => e.Apartment)
            .HasForeignKey(e => e.ApartmentId)
            .OnDelete(DeleteBehavior.SetNull);

            builder.HasMany(e => e.MaterialIssues)
            .WithOne(e => e.Apartment)
            .HasForeignKey(e => e.ApartmentId)
            .OnDelete(DeleteBehavior.SetNull);

            builder.HasMany(e => e.RentalContracts)
            .WithOne(e => e.Apartment)
            .HasForeignKey(e => e.ApartmentId)
            .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(e => e.SalesContract)
            .WithOne(e => e.Apartment) 
            .OnDelete(DeleteBehavior.SetNull);

            builder.ToTable(tb => tb.HasTrigger("TR_Apartments_ValidateFloorNumber"));

            builder.HasIndex(e => new { e.BuildingId, e.ApartmentNumber }, "UQ_Apartments_Building_Number").IsUnique();

            builder.HasIndex(e => new { e.ApartmentId, e.BuildingId }, "UQ_Apartments_Id_Building").IsUnique();

            builder.Property(e => e.ApartmentNumber).HasMaxLength(30);
            builder.Property(e => e.Area).HasColumnType("decimal(10, 2)");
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
        }
    }
}
