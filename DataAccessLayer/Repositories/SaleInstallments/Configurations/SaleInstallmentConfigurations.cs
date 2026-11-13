using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.SaleInstallments.Configurations
{
    internal class SaleInstallmentConfigurations : IEntityTypeConfiguration<SaleInstallment>
    {
        public void Configure(EntityTypeBuilder<SaleInstallment> builder)
        {
            builder.HasKey(e => e.SaleInstallmentId);
            builder.HasIndex(e => new { e.DueDate, e.SalesContractId }, "IX_SaleInstallments_DueDate");

            builder.HasIndex(e => new { e.SalesContractId, e.InstallmentNumber }, "UQ_SaleInstallments_Contract_Number").IsUnique();

            builder.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())");
            builder.Property(e => e.OriginalAmount).HasColumnType("decimal(18, 2)");

            builder.HasOne(d => d.SalesContract).WithMany(p => p.SaleInstallments)
                .HasForeignKey(d => d.SalesContractId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SaleInstallments_SalesContracts");
        }
    }
}

