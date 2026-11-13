using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.VwSupplierBalances.Configurations
{
    internal class VwSupplierBalanceConfigurations : IEntityTypeConfiguration<VwSupplierBalance>
    {
        public void Configure(EntityTypeBuilder<VwSupplierBalance> builder)
        {
            builder
                .HasNoKey()
                .ToView("vw_SupplierBalances");

            builder.Property(e => e.OutstandingBalance).HasColumnType("decimal(38, 2)");
            builder.Property(e => e.SupplierName).HasMaxLength(200);
            builder.Property(e => e.TotalPayments).HasColumnType("decimal(38, 2)");
            builder.Property(e => e.TotalPurchases).HasColumnType("decimal(38, 2)");
            builder.Property(e => e.TotalReturns).HasColumnType("decimal(38, 2)");
        }
    }
}

