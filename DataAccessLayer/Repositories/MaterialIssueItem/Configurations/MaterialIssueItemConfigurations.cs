using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.MaterialIssueItem.Configurations
{
    internal class MaterialIssueItemConfigurations : IEntityTypeConfiguration<DataAccessLayer.Entities.MaterialIssueItem>
    {
        public void Configure(EntityTypeBuilder<DataAccessLayer.Entities.MaterialIssueItem> builder )
        {
            builder.HasIndex(e => e.ItemId, "IX_MaterialIssueItems_Item");

            builder.HasIndex(e => new { e.MaterialIssueId, e.ItemId }, "UQ_MaterialIssueItems_Issue_Item").IsUnique();

            builder.Property(e => e.Quantity).HasColumnType("decimal(18, 3)");
            builder.Property(e => e.TotalCost)
                .HasComputedColumnSql("(CONVERT([decimal](18,2),[Quantity]*[UnitCost]))", true)
                .HasColumnType("decimal(18, 2)");
            builder.Property(e => e.UnitCost).HasColumnType("decimal(18, 4)");

            builder.HasOne(d => d.Item).WithMany(p => p.MaterialIssueItems)
                .HasForeignKey(d => d.ItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MaterialIssueItems_Items");

            builder.HasOne(d => d.MaterialIssue).WithMany(p => p.MaterialIssueItems)
                .HasForeignKey(d => d.MaterialIssueId)
                .HasConstraintName("FK_MaterialIssueItems_Issues");
        }
    }
}
