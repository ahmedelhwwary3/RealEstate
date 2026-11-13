using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.SalesContracts.Configurations
{
    internal class SalesContractConfigurations : IEntityTypeConfiguration<SalesContract>
    {
        public void Configure(EntityTypeBuilder<SalesContract> builder)
        {
            builder.HasKey(e => e.SalesContractId);
            builder.HasIndex(e => new { e.PersonId, e.ContractDate }, "IX_SalesContracts_Person_Date").IsDescending(false, true);

            builder.HasIndex(e => new { e.ContractStatus, e.ContractDate }, "IX_SalesContracts_Status_Date").IsDescending(false, true);

            builder.HasIndex(e => e.ContractNumber, "UQ_SalesContracts_ContractNumber").IsUnique();

            builder.HasIndex(e => e.ApartmentId, "UX_SalesContracts_Apartment_NotCancelled")
                .IsUnique()
                .HasFilter("([ContractStatus]<>(2))");

            builder.Property(e => e.ApartmentAreaSnapshot).HasColumnType("decimal(10, 2)");
            builder.Property(e => e.ApartmentNumberSnapshot).HasMaxLength(30);
            builder.Property(e => e.BuildingNameSnapshot).HasMaxLength(150);
            builder.Property(e => e.BuyerNameSnapshot).HasMaxLength(150);
            builder.Property(e => e.BuyerPhoneSnapshot).HasMaxLength(30);
            builder.Property(e => e.CancellationReason).HasMaxLength(500);
            builder.Property(e => e.CancelledAt).HasPrecision(0);
            builder.Property(e => e.CompanyNameSnapshot).HasMaxLength(200);
            builder.Property(e => e.ContractDate).HasDefaultValueSql("(CONVERT([date],sysdatetime()))");
            builder.Property(e => e.ContractNumber).HasMaxLength(40);
            builder.Property(e => e.ContractPrice).HasColumnType("decimal(18, 2)");
            builder.Property(e => e.ContractStatus).HasDefaultValue((byte)1);
            builder.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())");
            builder.Property(e => e.DownPayment).HasColumnType("decimal(18, 2)");
            builder.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();

            builder.HasOne(d => d.Apartment).WithOne(p => p.SalesContract)
                .HasForeignKey<SalesContract>(d => d.ApartmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalesContracts_Apartments");

            builder.HasOne(d => d.CancelledByNavigation).WithMany(p => p.SalesContractCancelledByNavigations)
                .HasForeignKey(d => d.CancelledBy)
                .HasConstraintName("FK_SalesContracts_CancelledBy");

            builder.HasOne(d => d.CreatedByNavigation).WithMany(p => p.SalesContractCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalesContracts_CreatedBy");

            builder.HasOne(d => d.Person).WithMany(p => p.SalesContracts)
                .HasForeignKey(d => d.PersonId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalesContracts_People");
        }
    }
}

