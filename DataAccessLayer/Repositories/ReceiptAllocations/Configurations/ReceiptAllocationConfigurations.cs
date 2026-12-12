using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using static Dapper.SqlMapper;

namespace DataAccessLayer.Repositories.ReceiptAllocations.Configurations
{
    internal class ReceiptAllocationConfigurations : IEntityTypeConfiguration<ReceiptAllocation>
    {
        public void Configure(EntityTypeBuilder<ReceiptAllocation> builder)
        { 

            builder.HasIndex(e => e.ReceiptId, "IX_ReceiptAllocations_Receipt");

            builder.HasIndex(e => e.RentalContractId, "IX_ReceiptAllocations_RentalContract").HasFilter("([RentalContractId] IS NOT NULL)");

            builder.HasIndex(e => e.RentalInstallmentId, "IX_ReceiptAllocations_RentalInstallment").HasFilter("([RentalInstallmentId] IS NOT NULL)");

            builder.HasIndex(e => e.SaleInstallmentId, "IX_ReceiptAllocations_SaleInstallment").HasFilter("([SaleInstallmentId] IS NOT NULL)");

            builder.HasIndex(e => e.SalesContractId, "IX_ReceiptAllocations_SalesContract").HasFilter("([SalesContractId] IS NOT NULL)");

            builder.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            builder.Property(e => e.ApartmentId).HasDefaultValue(1L);

            builder.HasOne(d => d.Receipt).WithMany(p => p.ReceiptAllocations)
                .HasForeignKey(d => d.ReceiptId)
                .HasConstraintName("FK_ReceiptAllocations_Receipts");
        }
    }
}
