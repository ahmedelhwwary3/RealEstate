using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.RentalRentIncreases.Configurations
{
    internal class RentalRentIncreaseConfigurations : IEntityTypeConfiguration<RentalRentIncrease>
    {
        public void Configure(EntityTypeBuilder<RentalRentIncrease> builder)
        {
            builder.HasKey(e => e.RentalRentIncreaseId);
            builder.HasIndex(e => e.RentalContractId, "UQ_RentalRentIncreases_Contract").IsUnique();

            builder.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())");
            builder.Property(e => e.NewRentAmount).HasColumnType("decimal(18, 2)");
            builder.Property(e => e.PreviousRentAmount).HasColumnType("decimal(18, 2)");

            builder.HasOne(d => d.CreatedByNavigation).WithMany(p => p.RentalRentIncreases)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RentalRentIncreases_Users");

            builder.HasOne(d => d.RentalContract).WithOne(p => p.RentalRentIncrease)
                .HasForeignKey<RentalRentIncrease>(d => d.RentalContractId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RentalRentIncreases_Contracts");
        }
    }
}

