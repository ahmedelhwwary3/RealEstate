//using DataAccessLayer.Data;
using DataAccessLayer.Entities;
using DataAccessLayer.Views;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

namespace DataAccessLayer;

public partial class RealEstateDbContext : DbContext
{
    public RealEstateDbContext()
    {
    }

    public RealEstateDbContext(DbContextOptions<RealEstateDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Apartment> Apartments { get; set; }

    public virtual DbSet<Building> Buildings { get; set; }

    public virtual DbSet<Expense> Expenses { get; set; }

    public virtual DbSet<Item> Items { get; set; }

    public virtual DbSet<MaterialIssue> MaterialIssues { get; set; }

    public virtual DbSet<MaterialIssueItem> MaterialIssueItems { get; set; }

    public virtual DbSet<Person> People { get; set; }

    public virtual DbSet<PurchaseInvoice> PurchaseInvoices { get; set; }

    public virtual DbSet<PurchaseInvoiceItem> PurchaseInvoiceItems { get; set; }

    public virtual DbSet<Receipt> Receipts { get; set; }

    public virtual DbSet<ReceiptAllocation> ReceiptAllocations { get; set; }

    public virtual DbSet<RentalContract> RentalContracts { get; set; }

    public virtual DbSet<RentalInstallment> RentalInstallments { get; set; }

    public virtual DbSet<SaleInstallment> SaleInstallments { get; set; }

    public virtual DbSet<SalesContract> SalesContracts { get; set; }

    public virtual DbSet<Setting> Settings { get; set; }

    public virtual DbSet<SupplierPayment> SupplierPayments { get; set; }

    public virtual DbSet<SupplierPaymentAllocation> SupplierPaymentAllocations { get; set; }

    public virtual DbSet< User> Users { get; set; }

    //public virtual DbSet<VwApartmentStatus> VwApartmentStatuses { get; set; }

    //public virtual DbSet<VwBuildingProfitability> VwBuildingProfitabilities { get; set; }

    //public virtual DbSet<VwItemStock> VwItemStocks { get; set; }

    //public virtual DbSet<VwPurchaseInvoiceBalance> VwPurchaseInvoiceBalances { get; set; }

    //public virtual DbSet<VwRentalContractStatus> VwRentalContractStatuses { get; set; }

    //public virtual DbSet<VwRentalInstallmentBalance> VwRentalInstallmentBalances { get; set; }

    //public virtual DbSet<VwSaleInstallmentBalance> VwSaleInstallmentBalances { get; set; }

    //public virtual DbSet<VwSalesContractBalance> VwSalesContractBalances { get; set; }
     
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.HasSequence("PurchaseInvoiceNumberSequence");
        modelBuilder.HasSequence("ReceiptNumberSequence");

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(RealEstateDbContext).Assembly);

        OnModelCreatingPartial(modelBuilder);
    }
      
    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
