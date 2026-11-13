using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.RentalContracts.Configurations
{
    internal class RentalContractConfigurations : IEntityTypeConfiguration<RentalContract>
    {
        public void Configure(EntityTypeBuilder<RentalContract> builder)
        {
            builder.HasKey(e => e.RentalContractId);
            builder.HasIndex(e => new { e.ApartmentId, e.ContractStatus }, "IX_RentalContracts_Apartment_Status");

            builder.HasIndex(e => new { e.PersonId, e.ContractDate }, "IX_RentalContracts_Person_Date").IsDescending(false, true);

            builder.HasIndex(e => new { e.ContractStatus, e.EndDate }, "IX_RentalContracts_Status_EndDate");

            builder.HasIndex(e => e.ContractNumber, "UQ_RentalContracts_ContractNumber").IsUnique();

            builder.Property(e => e.ApartmentAreaSnapshot).HasColumnType("decimal(10, 2)");
            builder.Property(e => e.ApartmentNumberSnapshot).HasMaxLength(30);
            builder.Property(e => e.BuildingNameSnapshot).HasMaxLength(150);
            builder.Property(e => e.CancellationReason).HasMaxLength(500);
            builder.Property(e => e.CancelledAt).HasPrecision(0);
            builder.Property(e => e.CompanyNameSnapshot).HasMaxLength(200);
            builder.Property(e => e.ContractDate).HasDefaultValueSql("(CONVERT([date],sysdatetime()))");
            builder.Property(e => e.ContractNumber).HasMaxLength(40);
            builder.Property(e => e.ContractStatus).HasDefaultValue((byte)1);
            builder.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())");
            builder.Property(e => e.RentAmount).HasColumnType("decimal(18, 2)");
            builder.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();
            builder.Property(e => e.SecurityDepositAgreed).HasColumnType("decimal(18, 2)");
            builder.Property(e => e.TenantNameSnapshot).HasMaxLength(150);
            builder.Property(e => e.TenantPhoneSnapshot).HasMaxLength(30);
            builder.Property(e => e.TerminationReason).HasMaxLength(500);

            builder.HasOne(d => d.Apartment).WithMany(p => p.RentalContracts)
                .HasForeignKey(d => d.ApartmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RentalContracts_Apartments");

            builder.HasOne(d => d.CancelledByNavigation).WithMany(p => p.RentalContractCancelledByNavigations)
                .HasForeignKey(d => d.CancelledBy)
                .HasConstraintName("FK_RentalContracts_CancelledBy");

            builder.HasOne(d => d.CreatedByNavigation).WithMany(p => p.RentalContractCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RentalContracts_CreatedBy");

            builder.HasOne(d => d.Person).WithMany(p => p.RentalContracts)
                .HasForeignKey(d => d.PersonId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RentalContracts_People");

            builder.HasOne(d => d.TerminatedByNavigation).WithMany(p => p.RentalContractTerminatedByNavigations)
                .HasForeignKey(d => d.TerminatedBy)
                .HasConstraintName("FK_RentalContracts_TerminatedBy");
        }
    }
}

