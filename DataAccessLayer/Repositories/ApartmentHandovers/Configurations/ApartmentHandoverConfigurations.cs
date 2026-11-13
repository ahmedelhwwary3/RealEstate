using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.ApartmentHandovers.Configurations
{
    internal class ApartmentHandoverConfigurations : IEntityTypeConfiguration<ApartmentHandover>
    {
        public void Configure(EntityTypeBuilder<ApartmentHandover> builder)
        {
            builder.HasKey(e => e.ApartmentHandoverId);
            builder.HasIndex(e => new { e.ApartmentId, e.HandoverDate }, "IX_ApartmentHandovers_Apartment_Date").IsDescending(false, true);

            builder.HasIndex(e => new { e.RentalContractId, e.HandoverType }, "UQ_ApartmentHandovers_Contract_Type").IsUnique();

            builder.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())");
            builder.Property(e => e.DamageDescription).HasMaxLength(1000);
            builder.Property(e => e.EstimatedDamageCost).HasColumnType("decimal(18, 2)");
            builder.Property(e => e.Notes).HasMaxLength(1000);

            builder.HasOne(d => d.Apartment).WithMany(p => p.ApartmentHandovers)
                .HasForeignKey(d => d.ApartmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ApartmentHandovers_Apartments");

            builder.HasOne(d => d.CreatedByNavigation).WithMany(p => p.ApartmentHandovers)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ApartmentHandovers_Users");

            builder.HasOne(d => d.RentalContract).WithMany(p => p.ApartmentHandovers)
                .HasForeignKey(d => d.RentalContractId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ApartmentHandovers_RentalContracts");
        }
    }
}

