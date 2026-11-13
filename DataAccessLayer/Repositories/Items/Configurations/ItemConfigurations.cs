using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.Items.Configurations
{
    internal class ItemConfigurations : IEntityTypeConfiguration<Item>
    {
        public void Configure(EntityTypeBuilder<Item> builder)
        {
            builder.HasKey(e => e.ItemId);
            builder.HasIndex(e => e.ItemCategoryId, "IX_Items_Category").HasFilter("([IsDeleted]=(0))");

            builder.HasIndex(e => e.ItemName, "IX_Items_Name").HasFilter("([IsDeleted]=(0))");

            builder.HasIndex(e => e.Barcode, "UX_Items_Barcode")
                .IsUnique()
                .HasFilter("([Barcode] IS NOT NULL AND [IsDeleted]=(0))");

            builder.Property(e => e.Barcode).HasMaxLength(100);
            builder.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())");
            builder.Property(e => e.Description).HasMaxLength(500);
            builder.Property(e => e.IsActive).HasDefaultValue(true);
            builder.Property(e => e.ItemName).HasMaxLength(200);
            builder.Property(e => e.MinimumStock).HasColumnType("decimal(18, 3)");
            builder.Property(e => e.ModifiedAt).HasPrecision(0);
            builder.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();

            builder.HasOne(d => d.CreatedByNavigation).WithMany(p => p.ItemCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Items_CreatedBy");

            builder.HasOne(d => d.ItemCategory).WithMany(p => p.Items)
                .HasForeignKey(d => d.ItemCategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Items_Categories");

            builder.HasOne(d => d.ModifiedByNavigation).WithMany(p => p.ItemModifiedByNavigations)
                .HasForeignKey(d => d.ModifiedBy)
                .HasConstraintName("FK_Items_ModifiedBy");

            builder.HasOne(d => d.Unit).WithMany(p => p.Items)
                .HasForeignKey(d => d.UnitId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Items_Units");
        }
    }
}

