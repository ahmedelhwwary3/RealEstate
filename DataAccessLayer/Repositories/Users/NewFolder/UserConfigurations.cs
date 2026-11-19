
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.Users.Configurations
{
    internal class UserConfigurations : IEntityTypeConfiguration<DataAccessLayer.Entities. User>
    {
        public void Configure(EntityTypeBuilder< Entities.User>builder )
        {
            builder.HasIndex(e => e.Username, "UQ_Users_Username").IsUnique();

            builder.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())");
            builder.Property(e => e.FullName).HasMaxLength(150);
            builder.Property(e => e.IsActive).HasDefaultValue(true);
            builder.Property(e => e.ModifiedAt).HasPrecision(0);
            builder.Property(e => e.PasswordHash).HasMaxLength(500);
            builder.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();
            builder.Property(e => e.Username).HasMaxLength(50);
        }
    }
}

