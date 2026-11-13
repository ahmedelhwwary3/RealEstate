using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.People.Configurations
{
    internal class PersonConfigurations : IEntityTypeConfiguration<Person>
    {
        public void Configure(EntityTypeBuilder<Person> builder)
        {
            builder.HasKey(e => e.PersonId);
            builder.HasIndex(e => e.FullName, "IX_People_FullName").HasFilter("([IsDeleted]=(0))");

            builder.HasIndex(e => e.NationalId, "IX_People_NationalId").HasFilter("([IsDeleted]=(0) AND [NationalId] IS NOT NULL)");

            builder.HasIndex(e => e.Phone, "IX_People_Phone").HasFilter("([IsDeleted]=(0))");

            builder.Property(e => e.Address).HasMaxLength(500);
            builder.Property(e => e.AlternatePhone).HasMaxLength(30);
            builder.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())");
            builder.Property(e => e.FullName).HasMaxLength(150);
            builder.Property(e => e.IsActive).HasDefaultValue(true);
            builder.Property(e => e.ModifiedAt).HasPrecision(0);
            builder.Property(e => e.NationalId).HasMaxLength(30);
            builder.Property(e => e.Notes).HasMaxLength(1000);
            builder.Property(e => e.Phone).HasMaxLength(30);
            builder.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();

            builder.HasOne(d => d.CreatedByNavigation).WithMany(p => p.PersonCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_People_CreatedBy");

            builder.HasOne(d => d.ModifiedByNavigation).WithMany(p => p.PersonModifiedByNavigations)
                .HasForeignKey(d => d.ModifiedBy)
                .HasConstraintName("FK_People_ModifiedBy");
        }
    }
}

