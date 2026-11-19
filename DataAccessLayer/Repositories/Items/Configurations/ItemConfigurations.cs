using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.Item.Configurations
{
    internal class ItemConfigurations : IEntityTypeConfiguration<DataAccessLayer.Entities.Item>
    {
        public void Configure(EntityTypeBuilder<DataAccessLayer.Entities.Item> builder )
        {
            builder.HasIndex(e => e.ItemName, "UQ_Items_Name").IsUnique();

            builder.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())");
            builder.Property(e => e.IsActive).HasDefaultValue(true);
            builder.Property(e => e.ItemName).HasMaxLength(200);
            builder.Property(e => e.MinimumStock).HasColumnType("decimal(18, 3)");
            builder.Property(e => e.ModifiedAt).HasPrecision(0);
            builder.Property(e => e.Notes).HasMaxLength(500);
            builder.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();

            builder.HasOne(d => d.CreatedByNavigation).WithMany(p => p.ItemCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Items_CreatedBy");

            builder.HasOne(d => d.ModifiedByNavigation).WithMany(p => p.ItemModifiedByNavigations)
                .HasForeignKey(d => d.ModifiedBy)
                .HasConstraintName("FK_Items_ModifiedBy");
        }
    }
}
