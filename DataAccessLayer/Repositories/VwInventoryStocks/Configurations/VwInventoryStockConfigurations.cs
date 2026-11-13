using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.VwInventoryStocks.Configurations
{
    internal class VwInventoryStockConfigurations : IEntityTypeConfiguration<VwInventoryStock>
    {
        public void Configure(EntityTypeBuilder<VwInventoryStock> builder)
        {
            builder
                .HasNoKey()
                .ToView("vw_InventoryStock");

            builder.Property(e => e.AverageUnitCost).HasColumnType("decimal(18, 4)");
            builder.Property(e => e.CategoryName).HasMaxLength(100);
            builder.Property(e => e.ItemName).HasMaxLength(200);
            builder.Property(e => e.MinimumStock).HasColumnType("decimal(18, 3)");
            builder.Property(e => e.QuantityOnHand).HasColumnType("decimal(18, 3)");
            builder.Property(e => e.StockValue).HasColumnType("decimal(37, 7)");
            builder.Property(e => e.UnitName).HasMaxLength(50);
        }
    }
}

