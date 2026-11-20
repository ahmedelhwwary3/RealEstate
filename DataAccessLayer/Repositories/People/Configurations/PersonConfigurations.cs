using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.People.Configurations
{
    public class PersonConfigurations : IEntityTypeConfiguration<Person>
    {
        public void Configure(EntityTypeBuilder<Person> builder )
        {
            builder.HasIndex(e => e.FullName, "IX_People_FullName");

            builder.HasIndex(e => e.Phone, "IX_People_Phone");

            builder.HasIndex(e => e.NationalId, "UX_People_NationalId")
                .IsUnique()
                .HasFilter("([NationalId] IS NOT NULL)");

            builder.Property(e => e.Address).HasMaxLength(500);
            builder.Property(e => e.AlternatePhone).HasMaxLength(30);
            builder.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())");
            builder.Property(e => e.FullName).HasMaxLength(200);
            builder.Property(e => e.IsActive).HasDefaultValue(true);
            builder.Property(e => e.ModifiedAt).HasPrecision(0);
            builder.Property(e => e.NationalId).HasMaxLength(30);
            builder.Property(e => e.Notes).HasMaxLength(1000);
            builder.Property(e => e.Phone).HasMaxLength(30);
            builder.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();
            builder.Property(e => e.TaxNumber).HasMaxLength(50);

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
