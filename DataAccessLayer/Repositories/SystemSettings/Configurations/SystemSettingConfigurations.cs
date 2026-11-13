using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.SystemSettings.Configurations
{
    internal class SystemSettingConfigurations : IEntityTypeConfiguration<SystemSetting>
    {
        public void Configure(EntityTypeBuilder<SystemSetting> builder)
        {
            builder.HasKey(e => e.SystemSettingsId);

            builder.Property(e => e.SystemSettingsId).HasDefaultValue(1);
            builder.Property(e => e.BackupEnabled).HasDefaultValue(true);
            builder.Property(e => e.BackupTime)
                .HasPrecision(0)
                .HasDefaultValue(new TimeOnly(23, 0, 0));
            builder.Property(e => e.ClientBackupPath).HasMaxLength(500);
            builder.Property(e => e.HostBackupPath).HasMaxLength(500);
            builder.Property(e => e.ModifiedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())");
            builder.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();
        }
    }
}

