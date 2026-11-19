using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.SalesContracts.Configurations
{
    internal class SalesContractConfigurations : IEntityTypeConfiguration<SalesContract>
    {
        public void Configure(EntityTypeBuilder<SalesContract> builder )
        {
            builder.HasIndex(e => new { e.PersonId, e.ContractDate }, "IX_SalesContracts_Person").IsDescending(false, true);

            builder.HasIndex(e => e.ApartmentId, "UQ_SalesContracts_Apartment").IsUnique();

            builder.Property(e => e.AreaAtContract).HasColumnType("decimal(10, 2)");
            builder.Property(e => e.ContractDate).HasDefaultValueSql("(CONVERT([date],sysdatetime()))");
            builder.Property(e => e.ContractPrice).HasColumnType("decimal(18, 2)");
            builder.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())");
            builder.Property(e => e.DownPayment).HasColumnType("decimal(18, 2)");
            builder.Property(e => e.ModifiedAt).HasPrecision(0);
            builder.Property(e => e.Notes).HasMaxLength(1000);
            builder.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();

            builder.HasOne(d => d.Apartment).WithOne(p => p.SalesContract)
                .HasForeignKey<SalesContract>(d => d.ApartmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalesContracts_Apartments");

            builder.HasOne(d => d.CreatedByNavigation).WithMany(p => p.SalesContractCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalesContracts_CreatedBy");

            builder.HasOne(d => d.ModifiedByNavigation).WithMany(p => p.SalesContractModifiedByNavigations)
                .HasForeignKey(d => d.ModifiedBy)
                .HasConstraintName("FK_SalesContracts_ModifiedBy");

            builder.HasOne(d => d.Person).WithMany(p => p.SalesContracts)
                .HasForeignKey(d => d.PersonId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalesContracts_People");
        }
    }
}
