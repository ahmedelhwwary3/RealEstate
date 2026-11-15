using DataAccessLayer.Enums;
using RepositoryLayer.Enums;
using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class User
{
    public long UserId { get; set; }

    public string Username { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string FullName { get; set; } = null!;

    public enUserType UserType { get; set; }

    public enRecordStatus Status { get; set; } = enRecordStatus.Active;

    public DateTime CreatedAt { get; set; }

    public byte[] RowVersion { get; set; } = null!;

    public virtual ICollection<ActivityLog> ActivityLogs { get; set; } = new List<ActivityLog>();

    public virtual ICollection<ApartmentHandover> ApartmentHandovers { get; set; } = new List<ApartmentHandover>();

    public virtual ICollection<Attachment> Attachments { get; set; } = new List<Attachment>();

    public virtual ICollection<Expense> Expenses { get; set; } = new List<Expense>();

    public virtual ICollection<FinancialReversal> FinancialReversals { get; set; } = new List<FinancialReversal>();

    public virtual ICollection<InventoryMovement> InventoryMovements { get; set; } = new List<InventoryMovement>();

    public virtual ICollection<Item> ItemCreatedByNavigations { get; set; } = new List<Item>();

    public virtual ICollection<Item> ItemModifiedByNavigations { get; set; } = new List<Item>();

    public virtual ICollection<MaterialIssue> MaterialIssues { get; set; } = new List<MaterialIssue>();

    public virtual ICollection<OtherIncome> OtherIncomes { get; set; } = new List<OtherIncome>();

    public virtual ICollection<Person> PersonCreatedByNavigations { get; set; } = new List<Person>();

    public virtual ICollection<Person> PersonModifiedByNavigations { get; set; } = new List<Person>();

    public virtual ICollection<PurchaseInvoice> PurchaseInvoices { get; set; } = new List<PurchaseInvoice>();

    public virtual ICollection<PurchaseReturn> PurchaseReturns { get; set; } = new List<PurchaseReturn>();

    public virtual ICollection<Receipt> Receipts { get; set; } = new List<Receipt>();

    public virtual ICollection<RentalContract> RentalContractCancelledByNavigations { get; set; } = new List<RentalContract>();

    public virtual ICollection<RentalContract> RentalContractCreatedByNavigations { get; set; } = new List<RentalContract>();

    public virtual ICollection<RentalContract> RentalContractTerminatedByNavigations { get; set; } = new List<RentalContract>();

    public virtual ICollection<RentalRentIncrease> RentalRentIncreases { get; set; } = new List<RentalRentIncrease>();

    public virtual ICollection<SaleAdditionalPayment> SaleAdditionalPayments { get; set; } = new List<SaleAdditionalPayment>();

    public virtual ICollection<SalesContract> SalesContractCancelledByNavigations { get; set; } = new List<SalesContract>();

    public virtual ICollection<SalesContract> SalesContractCreatedByNavigations { get; set; } = new List<SalesContract>();

    public virtual ICollection<Supplier> SupplierCreatedByNavigations { get; set; } = new List<Supplier>();

    public virtual ICollection<Supplier> SupplierModifiedByNavigations { get; set; } = new List<Supplier>();

    public virtual ICollection<SupplierPayment> SupplierPayments { get; set; } = new List<SupplierPayment>();
}
