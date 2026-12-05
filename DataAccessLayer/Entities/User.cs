using DataAccessLayer.Repositories.Users.Enums;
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

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? ModifiedAt { get; set; }

    public byte[] RowVersion { get; set; } = null!;

    public virtual ICollection<Apartment> ApartmentCreatedByNavigations { get; set; } = new List<Apartment>();

    public virtual ICollection<Apartment> ApartmentModifiedByNavigations { get; set; } = new List<Apartment>();

    public virtual ICollection<Building> BuildingCreatedByNavigations { get; set; } = new List<Building>();

    public virtual ICollection<Building> BuildingModifiedByNavigations { get; set; } = new List<Building>();

    public virtual ICollection<Expense> ExpenseCreatedByNavigations { get; set; } = new List<Expense>();

    public virtual ICollection<Expense> ExpenseModifiedByNavigations { get; set; } = new List<Expense>();

    public virtual ICollection<Item> ItemCreatedByNavigations { get; set; } = new List<Item>();

    public virtual ICollection<Item> ItemModifiedByNavigations { get; set; } = new List<Item>();

    public virtual ICollection<MaterialIssue> MaterialIssueCreatedByNavigations { get; set; } = new List<MaterialIssue>();

    public virtual ICollection<MaterialIssue> MaterialIssueModifiedByNavigations { get; set; } = new List<MaterialIssue>();

    public virtual ICollection<Person> PersonCreatedByNavigations { get; set; } = new List<Person>();

    public virtual ICollection<Person> PersonModifiedByNavigations { get; set; } = new List<Person>();

    public virtual ICollection<PurchaseInvoice> PurchaseInvoiceCreatedByNavigations { get; set; } = new List<PurchaseInvoice>();

    public virtual ICollection<PurchaseInvoice> PurchaseInvoiceModifiedByNavigations { get; set; } = new List<PurchaseInvoice>();

    public virtual ICollection<Receipt> ReceiptCreatedByNavigations { get; set; } = new List<Receipt>();

    public virtual ICollection<Receipt> ReceiptModifiedByNavigations { get; set; } = new List<Receipt>();

    public virtual ICollection<RentalContract> RentalContractCreatedByNavigations { get; set; } = new List<RentalContract>();

    public virtual ICollection<RentalContract> RentalContractModifiedByNavigations { get; set; } = new List<RentalContract>();

    public virtual ICollection<SalesContract> SalesContractCreatedByNavigations { get; set; } = new List<SalesContract>();

    public virtual ICollection<SalesContract> SalesContractModifiedByNavigations { get; set; } = new List<SalesContract>();

    public virtual ICollection<Setting> Settings { get; set; } = new List<Setting>();

    public virtual ICollection<SupplierPayment> SupplierPaymentCreatedByNavigations { get; set; } = new List<SupplierPayment>();

    public virtual ICollection<SupplierPayment> SupplierPaymentModifiedByNavigations { get; set; } = new List<SupplierPayment>();
}
