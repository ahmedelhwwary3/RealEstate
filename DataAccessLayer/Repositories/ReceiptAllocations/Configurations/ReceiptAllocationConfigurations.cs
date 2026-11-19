using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.ReceiptAllocations.Configurations
{
    internal class ReceiptAllocationConfigurations : IEntityTypeConfiguration<ReceiptAllocation>
    {
        public void Configure(EntityTypeBuilder<ReceiptAllocation> builder )
        {
            builder.HasIndex(e => e.ReceiptId, "IX_ReceiptAllocations_Receipt");

            builder.HasIndex(e => e.RentalContractId, "IX_ReceiptAllocations_RentalContract").HasFilter("([RentalContractId] IS NOT NULL)");

            builder.HasIndex(e => e.RentalInstallmentId, "IX_ReceiptAllocations_RentalInstallment").HasFilter("([RentalInstallmentId] IS NOT NULL)");

            builder.HasIndex(e => e.SaleInstallmentId, "IX_ReceiptAllocations_SaleInstallment").HasFilter("([SaleInstallmentId] IS NOT NULL)");

            builder.HasIndex(e => e.SalesContractId, "IX_ReceiptAllocations_SalesContract").HasFilter("([SalesContractId] IS NOT NULL)");

            builder.Property(e => e.Amount).HasColumnType("decimal(18, 2)");

            builder.HasOne(d => d.Receipt).WithMany(p => p.ReceiptAllocations)
                .HasForeignKey(d => d.ReceiptId)
                .HasConstraintName("FK_ReceiptAllocations_Receipts");

            builder.HasOne(d => d.RentalContract).WithMany(p => p.ReceiptAllocations)
                .HasForeignKey(d => d.RentalContractId)
                .HasConstraintName("FK_ReceiptAllocations_RentalContracts");

            builder.HasOne(d => d.RentalInstallment).WithMany(p => p.ReceiptAllocations)
                .HasForeignKey(d => d.RentalInstallmentId)
                .HasConstraintName("FK_ReceiptAllocations_RentalInstallments");

            builder.HasOne(d => d.SaleInstallment).WithMany(p => p.ReceiptAllocations)
                .HasForeignKey(d => d.SaleInstallmentId)
                .HasConstraintName("FK_ReceiptAllocations_SaleInstallments");

            builder.HasOne(d => d.SalesContract).WithMany(p => p.ReceiptAllocations)
                .HasForeignKey(d => d.SalesContractId)
                .HasConstraintName("FK_ReceiptAllocations_SalesContracts");
        }
    }
}
