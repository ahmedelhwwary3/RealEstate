using DataAccessLayer.Repositories.Expenses.Enums;
using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class Expense
{
    public long ExpenseId { get; set; }

    public DateOnly ExpenseDate { get; set; }

    public enExpenseCategory Category { get; set; }

    public long BuildingId { get; set; }

    public long? ApartmentId { get; set; }

    public decimal Amount { get; set; }

    public string Description { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public long CreatedBy { get; set; }

    public DateTime? ModifiedAt { get; set; }

    public long? ModifiedBy { get; set; }

    public byte[] RowVersion { get; set; } = null!;

    public virtual Apartment? Apartment { get; set; }

    public virtual Building Building { get; set; } = null!;

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual User? ModifiedByNavigation { get; set; }
}
