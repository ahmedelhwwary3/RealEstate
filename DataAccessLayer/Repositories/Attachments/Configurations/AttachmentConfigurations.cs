using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Repositories.Attachments.Configurations
{
    internal class AttachmentConfigurations : IEntityTypeConfiguration<Attachment>
    {
        public void Configure(EntityTypeBuilder<Attachment> builder)
        {
            builder.HasIndex(e => new { e.EntityType, e.EntityId }, "IX_Attachments_builder").HasFilter("([Status]<>(3))");

            builder.Property(e => e.Description).HasMaxLength(500);
            builder.Property(e => e.FileExtension).HasMaxLength(20);
            builder.Property(e => e.FileName).HasMaxLength(260);
            builder.Property(e => e.FilePath).HasMaxLength(1000);
            builder.Property(e => e.Status).HasDefaultValue((byte)1);
            builder.Property(e => e.StoredFileName).HasMaxLength(260);
            builder.Property(e => e.UploadedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())");

            builder.HasOne(d => d.UploadedByNavigation).WithMany(p => p.Attachments)
                .HasForeignKey(d => d.UploadedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Attachments_Users");
        }
    }
}

