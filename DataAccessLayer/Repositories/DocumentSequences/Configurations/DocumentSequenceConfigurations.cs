using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.DocumentSequences.Configurations
{
    internal class DocumentSequenceConfigurations : IEntityTypeConfiguration<DocumentSequence>
    {
        public void Configure(EntityTypeBuilder<DocumentSequence> builder)
        {
            builder.HasKey(e => e.DocumentSequenceId);
            builder.HasIndex(e => new { e.DocumentType, e.SequenceYear }, "UQ_DocumentSequences_Type_Year").IsUnique();

            builder.Property(e => e.DocumentType).HasMaxLength(30);
            builder.Property(e => e.ModifiedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())");
        }
    }
}

