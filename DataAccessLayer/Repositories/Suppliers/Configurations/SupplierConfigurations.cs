using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.Suppliers.Configurations
{
    internal class SupplierConfigurations : IEntityTypeConfiguration<Supplier>
    {
        public void Configure(EntityTypeBuilder<Supplier> builder)
        {
            builder.HasKey(e => e.SupplierId);
            builder.HasIndex(e => e.SupplierName, "IX_Suppliers_Name").HasFilter("([IsDeleted]=(0))");

            builder.HasIndex(e => e.Phone, "IX_Suppliers_Phone").HasFilter("([IsDeleted]=(0) AND [Phone] IS NOT NULL)");

            builder.Property(e => e.Address).HasMaxLength(500);
            builder.Property(e => e.AlternatePhone).HasMaxLength(30);
            builder.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())");
            builder.Property(e => e.IsActive).HasDefaultValue(true);
            builder.Property(e => e.ModifiedAt).HasPrecision(0);
            builder.Property(e => e.Notes).HasMaxLength(1000);
            builder.Property(e => e.Phone).HasMaxLength(30);
            builder.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();
            builder.Property(e => e.SupplierName).HasMaxLength(200);
            builder.Property(e => e.TaxNumber).HasMaxLength(50);

            builder.HasOne(d => d.CreatedByNavigation).WithMany(p => p.SupplierCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Suppliers_CreatedBy");

            builder.HasOne(d => d.ModifiedByNavigation).WithMany(p => p.SupplierModifiedByNavigations)
                .HasForeignKey(d => d.ModifiedBy)
                .HasConstraintName("FK_Suppliers_ModifiedBy");
        }
    }
}

