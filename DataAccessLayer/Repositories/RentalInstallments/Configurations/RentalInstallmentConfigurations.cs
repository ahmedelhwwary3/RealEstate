using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.RentalInstallments.Configurations
{
    internal class RentalInstallmentConfigurations : IEntityTypeConfiguration<RentalInstallment>
    {
        public void Configure(EntityTypeBuilder<RentalInstallment> builder )
        {
            builder.HasIndex(e => e.DueDate, "IX_RentalInstallments_DueDate");

            builder.HasIndex(e => new { e.RentalContractId, e.InstallmentNumber }, "UQ_RentalInstallments_Contract_Number").IsUnique();

            builder.Property(e => e.Amount).HasColumnType("decimal(18, 2)");

            builder.HasOne(d => d.RentalContract).WithMany(p => p.RentalInstallments)
                .HasForeignKey(d => d.RentalContractId)
                .HasConstraintName("FK_RentalInstallments_RentalContracts");
        }
    }
}
