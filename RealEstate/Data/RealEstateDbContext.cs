using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using RealEstate.X;

namespace RealEstate.Data;

public partial class RealEstateDbContext : DbContext
{
    public RealEstateDbContext(DbContextOptions<RealEstateDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Apartment> Apartments { get; set; }

    public virtual DbSet<Building> Buildings { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Apartment>(entity =>
        {
            entity.ToTable(tb => tb.HasTrigger("TR_Apartments_ValidateFloorNumber"));

            entity.HasIndex(e => new { e.BuildingId, e.ApartmentNumber }, "UQ_Apartments_Building_Number").IsUnique();

            entity.HasIndex(e => new { e.ApartmentId, e.BuildingId }, "UQ_Apartments_Id_Building").IsUnique();

            entity.Property(e => e.ApartmentNumber).HasMaxLength(30);
            entity.Property(e => e.Area).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.ModifiedAt).HasPrecision(0);
            entity.Property(e => e.Notes).HasMaxLength(1000);
            entity.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();
            entity.Property(e => e.SuggestedRentPrice).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.SuggestedSalePrice).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Building).WithMany(p => p.Apartments)
                .HasForeignKey(d => d.BuildingId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Apartments_Buildings");
        });

        modelBuilder.Entity<Building>(entity =>
        {
            entity.HasIndex(e => e.BuildingName, "UQ_Buildings_Name").IsUnique();

            entity.Property(e => e.Address).HasMaxLength(500);
            entity.Property(e => e.BuildingName).HasMaxLength(150);
            entity.Property(e => e.ConstructionDate).HasDefaultValueSql("(CONVERT([date],getdate()))");
            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.FloorsCount).HasDefaultValue((byte)1);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.ModifiedAt).HasPrecision(0);
            entity.Property(e => e.Notes).HasMaxLength(1000);
            entity.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();
        });
        modelBuilder.HasSequence("PurchaseInvoiceNumberSequence");
        modelBuilder.HasSequence("ReceiptNumberSequence");

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
