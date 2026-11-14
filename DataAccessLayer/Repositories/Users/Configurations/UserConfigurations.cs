using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.Users.Configurations
{
    internal class UserConfigurations : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(e => e.UserId);
            builder.HasIndex(e => new { e.UserType, e.Status }, "IX_Users_UserType_Status");

            builder.HasIndex(e => e.Username, "UX_Users_Username")
                .IsUnique()
                .HasFilter("([Status]<>(3))");

            builder.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())");
            builder.Property(e => e.FullName).HasMaxLength(150);
            builder.Property(e => e.PasswordHash).HasMaxLength(500);
            builder.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();
            builder.Property(e => e.Username).HasMaxLength(50);
        }
    }
}

