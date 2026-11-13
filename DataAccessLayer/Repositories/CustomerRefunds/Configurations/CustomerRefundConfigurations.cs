using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.CustomerRefunds.Configurations
{
    internal class CustomerRefundConfigurations : IEntityTypeConfiguration<CustomerRefund>
    {
        public void Configure(EntityTypeBuilder<CustomerRefund> builder)
        {
            builder.HasKey(e => e.CustomerRefundId);
            builder.HasIndex(e => e.RentalContractId, "IX_CustomerRefunds_RentalContract").HasFilter("([RentalContractId] IS NOT NULL)");

            builder.HasIndex(e => e.SalesContractId, "IX_CustomerRefunds_SalesContract").HasFilter("([SalesContractId] IS NOT NULL)");

            builder.HasIndex(e => e.RefundNumber, "UQ_CustomerRefunds_Number").IsUnique();

            builder.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            builder.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())");
            builder.Property(e => e.Notes).HasMaxLength(1000);
            builder.Property(e => e.PersonNameSnapshot).HasMaxLength(150);
            builder.Property(e => e.Reason).HasMaxLength(1000);
            builder.Property(e => e.RefundDate).HasDefaultValueSql("(CONVERT([date],sysdatetime()))");
            builder.Property(e => e.RefundNumber).HasMaxLength(40);

            builder.HasOne(d => d.Person).WithMany(p => p.CustomerRefunds)
                .HasForeignKey(d => d.PersonId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CustomerRefunds_People");

            builder.HasOne(d => d.RentalContract).WithMany(p => p.CustomerRefunds)
                .HasForeignKey(d => d.RentalContractId)
                .HasConstraintName("FK_CustomerRefunds_RentalContracts");

            builder.HasOne(d => d.RentalDepositSettlement).WithMany(p => p.CustomerRefunds)
                .HasForeignKey(d => d.RentalDepositSettlementId)
                .HasConstraintName("FK_CustomerRefunds_DepositSettlements");

            builder.HasOne(d => d.SalesContract).WithMany(p => p.CustomerRefunds)
                .HasForeignKey(d => d.SalesContractId)
                .HasConstraintName("FK_CustomerRefunds_SalesContracts");
        }
    }
}

