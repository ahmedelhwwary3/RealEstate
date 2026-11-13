using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.InventoryMovements.Configurations
{
    internal class InventoryMovementConfigurations : IEntityTypeConfiguration<InventoryMovement>
    {
        public void Configure(EntityTypeBuilder<InventoryMovement> builder)
        {
            builder.HasKey(e => e.InventoryMovementId);
            builder.HasIndex(e => new { e.ItemId, e.MovementDate }, "IX_InventoryMovements_Item_Date").IsDescending(false, true);

            builder.HasIndex(e => new { e.ReferenceType, e.ReferenceId }, "UX_InventoryMovements_Source").IsUnique();

            builder.Property(e => e.AverageCostAfter).HasColumnType("decimal(18, 4)");
            builder.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())");
            builder.Property(e => e.QuantityAfter).HasColumnType("decimal(18, 3)");
            builder.Property(e => e.QuantityIn).HasColumnType("decimal(18, 3)");
            builder.Property(e => e.QuantityOut).HasColumnType("decimal(18, 3)");
            builder.Property(e => e.ReferenceNumber).HasMaxLength(40);
            builder.Property(e => e.TotalCost).HasColumnType("decimal(18, 2)");
            builder.Property(e => e.UnitCost).HasColumnType("decimal(18, 4)");

            builder.HasOne(d => d.CreatedByNavigation).WithMany(p => p.InventoryMovements)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InventoryMovements_Users");

            builder.HasOne(d => d.Item).WithMany(p => p.InventoryMovements)
                .HasForeignKey(d => d.ItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InventoryMovements_Items");
        }
    }
}

