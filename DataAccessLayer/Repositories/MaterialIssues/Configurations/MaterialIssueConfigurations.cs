using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.MaterialIssues.Configurations
{
    internal class MaterialIssueConfigurations : IEntityTypeConfiguration<MaterialIssue>
    {
        public void Configure(EntityTypeBuilder<MaterialIssue> builder)
        {
            builder.HasKey(e => e.MaterialIssueId);
            builder.HasIndex(e => new { e.BuildingId, e.IssueDate }, "IX_MaterialIssues_Building_Date").IsDescending(false, true);

            builder.HasIndex(e => e.IssueNumber, "UQ_MaterialIssues_Number").IsUnique();

            builder.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())");
            builder.Property(e => e.IssueDate).HasDefaultValueSql("(CONVERT([date],sysdatetime()))");
            builder.Property(e => e.IssueNumber).HasMaxLength(40);
            builder.Property(e => e.Notes).HasMaxLength(1000);

            builder.HasOne(d => d.Building).WithMany(p => p.MaterialIssues)
                .HasForeignKey(d => d.BuildingId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MaterialIssues_Buildings");

            builder.HasOne(d => d.CreatedByNavigation).WithMany(p => p.MaterialIssues)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MaterialIssues_Users");
        }
    }
}

