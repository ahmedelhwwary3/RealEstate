using RepositoryLayer.Enums;
using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class ExpenseCategory
{
    public int ExpenseCategoryId { get; set; }

    public string CategoryName { get; set; } = null!;

    public string? Description { get; set; }

    public enRecordStatus Status { get; set; }

    public virtual ICollection<Expense> Expenses { get; set; } = new List<Expense>();
}
