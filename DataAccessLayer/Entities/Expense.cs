using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class Expense
{
    public long ExpenseId { get; set; }

    public string ExpenseNumber { get; set; } = null!;

    public DateOnly ExpenseDate { get; set; }

    public int ExpenseCategoryId { get; set; }

    public long? BuildingId { get; set; }

    public decimal Amount { get; set; }

    public string Description { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public long CreatedBy { get; set; }

    public virtual Building? Building { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual ExpenseCategory ExpenseCategory { get; set; } = null!;
}
