using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.RentalInstallments.Configurations
{
    internal class RentalInstallmentConfigurations : IEntityTypeConfiguration<RentalInstallment>
    {
        public void Configure(EntityTypeBuilder<RentalInstallment> builder)
        {
            builder.HasKey(e => e.RentalInstallmentId);
            builder.HasIndex(e => new { e.DueDate, e.RentalContractId }, "IX_RentalInstallments_DueDate");

            builder.HasIndex(e => new { e.RentalContractId, e.InstallmentNumber }, "UQ_RentalInstallments_Contract_Number").IsUnique();

            builder.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())");
            builder.Property(e => e.OriginalAmount).HasColumnType("decimal(18, 2)");

            builder.HasOne(d => d.RentalContract).WithMany(p => p.RentalInstallments)
                .HasForeignKey(d => d.RentalContractId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RentalInstallments_RentalContracts");
        }
    }
}

