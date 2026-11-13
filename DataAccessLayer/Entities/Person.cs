using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class Person
{
    public long PersonId { get; set; }

    public string FullName { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public string? AlternatePhone { get; set; }

    public string? NationalId { get; set; }

    public string? Address { get; set; }

    public string? Notes { get; set; }

    public bool IsActive { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime CreatedAt { get; set; }

    public long CreatedBy { get; set; }

    public DateTime? ModifiedAt { get; set; }

    public long? ModifiedBy { get; set; }

    public byte[] RowVersion { get; set; } = null!;

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual ICollection<CustomerRefund> CustomerRefunds { get; set; } = new List<CustomerRefund>();

    public virtual User? ModifiedByNavigation { get; set; }

    public virtual ICollection<Receipt> Receipts { get; set; } = new List<Receipt>();

    public virtual ICollection<RentalContract> RentalContracts { get; set; } = new List<RentalContract>();

    public virtual ICollection<SalesContract> SalesContracts { get; set; } = new List<SalesContract>();
}
