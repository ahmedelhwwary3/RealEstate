using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.ItemStockBalances.Configurations
{
    internal class ItemStockBalanceConfigurations : IEntityTypeConfiguration<ItemStockBalance>
    {
        public void Configure(EntityTypeBuilder<ItemStockBalance> builder)
        {
            builder.HasKey(e => e.ItemId);

            builder.Property(e => e.ItemId).ValueGeneratedNever();
            builder.Property(e => e.AverageUnitCost).HasColumnType("decimal(18, 4)");
            builder.Property(e => e.LastUpdatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())");
            builder.Property(e => e.QuantityOnHand).HasColumnType("decimal(18, 3)");
            builder.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();

            builder.HasOne(d => d.Item).WithOne(p => p.ItemStockBalance)
                .HasForeignKey<ItemStockBalance>(d => d.ItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ItemStockBalances_Items");
        }
    }
}

