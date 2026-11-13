using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.RentalDepositSettlements.Configurations
{
    internal class RentalDepositSettlementConfigurations : IEntityTypeConfiguration<RentalDepositSettlement>
    {
        public void Configure(EntityTypeBuilder<RentalDepositSettlement> builder)
        {
            builder.HasKey(e => e.RentalDepositSettlementId);
            builder.HasIndex(e => e.RentalContractId, "UQ_RentalDepositSettlements_Contract").IsUnique();

            builder.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())");
            builder.Property(e => e.DamageDescription).HasMaxLength(1000);
            builder.Property(e => e.EstimatedDamageCost).HasColumnType("decimal(18, 2)");
            builder.Property(e => e.Notes).HasMaxLength(1000);
            builder.Property(e => e.RefundAmount).HasColumnType("decimal(18, 2)");
            builder.Property(e => e.RetainedAmount).HasColumnType("decimal(18, 2)");

            builder.HasOne(d => d.RentalContract).WithOne(p => p.RentalDepositSettlement)
                .HasForeignKey<RentalDepositSettlement>(d => d.RentalContractId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RentalDepositSettlements_Contracts");
        }
    }
}

