using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using CompanyInformationEntity = DataAccessLayer.Entities.CompanyInformation;

namespace DataAccessLayer.Repositories.CompanyInformation.Configurations
{
    internal class CompanyInformationConfigurations : IEntityTypeConfiguration<CompanyInformationEntity>
    {
        public void Configure(EntityTypeBuilder<CompanyInformationEntity> builder)
        {
            builder.ToTable("CompanyInformation");

            builder.Property(e => e.CompanyInformationId).HasDefaultValue(1);
            builder.Property(e => e.Address).HasMaxLength(500);
            builder.Property(e => e.CompanyName).HasMaxLength(200);
            builder.Property(e => e.LogoPath).HasMaxLength(500);
            builder.Property(e => e.ModifiedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())");
            builder.Property(e => e.MainPhone).HasMaxLength(30);
            builder.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();
        }
    }
}
