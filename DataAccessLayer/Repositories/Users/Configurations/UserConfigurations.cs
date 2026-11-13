using DataAccessLayer.Entities; 
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection.Emit;

namespace RepositoryLayer.Repositories.Users.Configurations
{
    internal class UserConfigurations : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {

            builder.HasIndex(e => new { e.UserType, e.IsActive }, "IX_Users_UserType_IsActive").HasFilter("([IsDeleted]=(0))");

            builder.HasIndex(e => e.Username, "UX_Users_Username")
                .IsUnique()
                .HasFilter("([IsDeleted]=(0))");

            builder.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())");
            builder.Property(e => e.FullName).HasMaxLength(150);
            builder.Property(e => e.IsActive).HasDefaultValue(true);
            builder.Property(e => e.PasswordHash).HasMaxLength(500);
            builder.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();
            builder.Property(e => e.Username).HasMaxLength(50);
        }
    }
}
