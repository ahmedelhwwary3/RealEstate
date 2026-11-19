using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.MaterialIssue.Configurations
{
    internal class MaterialIssueConfigurations : IEntityTypeConfiguration<DataAccessLayer.Entities.MaterialIssue>
    {
        public void Configure(EntityTypeBuilder<DataAccessLayer.Entities.MaterialIssue> builder )
        {
            builder.HasIndex(e => e.ApartmentId, "IX_MaterialIssues_Apartment").HasFilter("([ApartmentId] IS NOT NULL)");

            builder.HasIndex(e => new { e.BuildingId, e.IssueDate }, "IX_MaterialIssues_Building_Date").IsDescending(false, true);

            builder.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())");
            builder.Property(e => e.IssueDate).HasDefaultValueSql("(CONVERT([date],sysdatetime()))");
            builder.Property(e => e.ModifiedAt).HasPrecision(0);
            builder.Property(e => e.Notes).HasMaxLength(1000);
            builder.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();

            builder.HasOne(d => d.Building).WithMany(p => p.MaterialIssues)
                .HasForeignKey(d => d.BuildingId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MaterialIssues_Buildings");

            builder.HasOne(d => d.CreatedByNavigation).WithMany(p => p.MaterialIssueCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MaterialIssues_CreatedBy");

            builder.HasOne(d => d.ModifiedByNavigation).WithMany(p => p.MaterialIssueModifiedByNavigations)
                .HasForeignKey(d => d.ModifiedBy)
                .HasConstraintName("FK_MaterialIssues_ModifiedBy");

            builder.HasOne(d => d.Apartment).WithMany(p => p.MaterialIssues)
                .HasPrincipalKey(p => new { p.ApartmentId, p.BuildingId })
                .HasForeignKey(d => new { d.ApartmentId, d.BuildingId })
                .HasConstraintName("FK_MaterialIssues_Apartments");
        }
    }
}
