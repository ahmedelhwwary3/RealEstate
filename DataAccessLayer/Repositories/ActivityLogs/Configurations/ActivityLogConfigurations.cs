using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.ActivityLogs.Configurations
{
    internal class ActivityLogConfigurations : IEntityTypeConfiguration<ActivityLog>
    {
        public void Configure(EntityTypeBuilder<ActivityLog> builder)
        {
            builder.HasKey(e => e.ActivityLogId);
            builder.HasIndex(e => new { e.EntityType, e.EntityId, e.CreatedAt }, "IX_ActivityLogs_Entity").IsDescending(false, false, true);

            builder.HasIndex(e => new { e.UserId, e.CreatedAt }, "IX_ActivityLogs_User_Date").IsDescending(false, true);

            builder.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())");
            builder.Property(e => e.Description).HasMaxLength(1000);
            builder.Property(e => e.EntityType).HasMaxLength(50);

            builder.HasOne(d => d.User).WithMany(p => p.ActivityLogs)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ActivityLogs_Users");
        }
    }
}

