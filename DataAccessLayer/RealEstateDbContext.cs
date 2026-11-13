using System;
using System.Collections.Generic;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;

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

    public virtual DbSet<ActivityLog> ActivityLogs { get; set; }

    public virtual DbSet<Apartment> Apartments { get; set; }

    public virtual DbSet<ApartmentHandover> ApartmentHandovers { get; set; }

    public virtual DbSet<Attachment> Attachments { get; set; }

    public virtual DbSet<BackupHistory> BackupHistories { get; set; }

    public virtual DbSet<Building> Buildings { get; set; }

    public virtual DbSet<CashTransaction> CashTransactions { get; set; }

    public virtual DbSet<CompanyInformation> CompanyInformations { get; set; }

    public virtual DbSet<CustomerRefund> CustomerRefunds { get; set; }

    public virtual DbSet<DocumentSequence> DocumentSequences { get; set; }

    public virtual DbSet<Expense> Expenses { get; set; }

    public virtual DbSet<ExpenseCategory> ExpenseCategories { get; set; }

    public virtual DbSet<FinancialReversal> FinancialReversals { get; set; }

    public virtual DbSet<FinishingType> FinishingTypes { get; set; }

    public virtual DbSet<Floor> Floors { get; set; }

    public virtual DbSet<InventoryMovement> InventoryMovements { get; set; }

    public virtual DbSet<Item> Items { get; set; }

    public virtual DbSet<ItemCategory> ItemCategories { get; set; }

    public virtual DbSet<ItemStockBalance> ItemStockBalances { get; set; }

    public virtual DbSet<MaterialIssue> MaterialIssues { get; set; }

    public virtual DbSet<MaterialIssueItem> MaterialIssueItems { get; set; }

    public virtual DbSet<OtherIncome> OtherIncomes { get; set; }

    public virtual DbSet<OtherIncomeCategory> OtherIncomeCategories { get; set; }

    public virtual DbSet<Person> People { get; set; }

    public virtual DbSet<PurchaseInvoice> PurchaseInvoices { get; set; }

    public virtual DbSet<PurchaseInvoiceItem> PurchaseInvoiceItems { get; set; }

    public virtual DbSet<PurchaseReturn> PurchaseReturns { get; set; }

    public virtual DbSet<PurchaseReturnItem> PurchaseReturnItems { get; set; }

    public virtual DbSet<Receipt> Receipts { get; set; }

    public virtual DbSet<ReceiptAllocation> ReceiptAllocations { get; set; }

    public virtual DbSet<RentalContract> RentalContracts { get; set; }

    public virtual DbSet<RentalDepositSettlement> RentalDepositSettlements { get; set; }

    public virtual DbSet<RentalInstallment> RentalInstallments { get; set; }

    public virtual DbSet<RentalRentIncrease> RentalRentIncreases { get; set; }

    public virtual DbSet<SaleAdditionalPayment> SaleAdditionalPayments { get; set; }

    public virtual DbSet<SaleInstallment> SaleInstallments { get; set; }

    public virtual DbSet<SalesContract> SalesContracts { get; set; }

    public virtual DbSet<Supplier> Suppliers { get; set; }

    public virtual DbSet<SupplierPayment> SupplierPayments { get; set; }

    public virtual DbSet<SupplierPaymentAllocation> SupplierPaymentAllocations { get; set; }

    public virtual DbSet<SystemSetting> SystemSettings { get; set; }

    public virtual DbSet<UnitOfMeasure> UnitsOfMeasures { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<VwInventoryStock> VwInventoryStocks { get; set; }

    public virtual DbSet<VwSupplierBalance> VwSupplierBalances { get; set; } 

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(RealEstateDbContext).Assembly);
        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
