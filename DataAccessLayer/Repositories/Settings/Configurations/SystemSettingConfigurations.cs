
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.Settings.Configurations
{
    internal class SystemSettingConfigurations : IEntityTypeConfiguration<DataAccessLayer.Entities. Setting>
    {
        public void Configure(EntityTypeBuilder<DataAccessLayer.Entities.Setting> builder)
        {
            builder.HasKey(e => e.SettingsId);

            builder.Property(e => e.SettingsId).HasDefaultValue(1);
            builder.Property(e => e.Address).HasMaxLength(500);
            builder.Property(e => e.BackupTime)
                .HasPrecision(0)
                .HasDefaultValue(new TimeOnly(23, 0, 0));
            builder.Property(e => e.CompanyName).HasMaxLength(200);
            builder.Property(e => e.LogoPath).HasMaxLength(500);
            builder.Property(e => e.MainPhone).HasMaxLength(30);
            builder.Property(e => e.ModifiedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())");
            builder.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();
            builder.Property(e => e.SecondaryPhone).HasMaxLength(30);

            builder.HasOne(d => d.ModifiedByNavigation).WithMany(p => p.Settings)
                .HasForeignKey(d => d.ModifiedBy)
                .HasConstraintName("FK_Settings_ModifiedBy");
        }
    }
}

