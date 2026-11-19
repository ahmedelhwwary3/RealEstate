using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.RentalContracts.Configurations
{
    internal class RentalContractConfigurations : IEntityTypeConfiguration<RentalContract>
    {
        public void Configure(EntityTypeBuilder<RentalContract> builder )
        {
            builder.HasIndex(e => new { e.ApartmentId, e.StartDate }, "IX_RentalContracts_Apartment").IsDescending(false, true);

            builder.HasIndex(e => new { e.PersonId, e.ContractDate }, "IX_RentalContracts_Person").IsDescending(false, true);

            builder.Property(e => e.ContractDate).HasDefaultValueSql("(CONVERT([date],sysdatetime()))");
            builder.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())");
            builder.Property(e => e.DeliveryNotes).HasMaxLength(1000);
            builder.Property(e => e.DepositRefundedAmount).HasColumnType("decimal(18, 2)");
            builder.Property(e => e.DepositSettlementNotes).HasMaxLength(1000);
            builder.Property(e => e.EndDate).HasComputedColumnSql("(dateadd(day,(-1),dateadd(month,[DurationMonths],[StartDate])))", true);
            builder.Property(e => e.ModifiedAt).HasPrecision(0);
            builder.Property(e => e.Notes).HasMaxLength(1000);
            builder.Property(e => e.RentAmount).HasColumnType("decimal(18, 2)");
            builder.Property(e => e.ReturnNotes).HasMaxLength(1000);
            builder.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();
            builder.Property(e => e.SecurityDepositAgreed).HasColumnType("decimal(18, 2)");

            builder.HasOne(d => d.Apartment).WithMany(p => p.RentalContracts)
                .HasForeignKey(d => d.ApartmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RentalContracts_Apartments");

            builder.HasOne(d => d.CreatedByNavigation).WithMany(p => p.RentalContractCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RentalContracts_CreatedBy");

            builder.HasOne(d => d.ModifiedByNavigation).WithMany(p => p.RentalContractModifiedByNavigations)
                .HasForeignKey(d => d.ModifiedBy)
                .HasConstraintName("FK_RentalContracts_ModifiedBy");

            builder.HasOne(d => d.Person).WithMany(p => p.RentalContracts)
                .HasForeignKey(d => d.PersonId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RentalContracts_People");
        }
    }
}
