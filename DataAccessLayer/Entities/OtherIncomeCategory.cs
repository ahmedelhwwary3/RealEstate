using RepositoryLayer.Enums;
using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class OtherIncomeCategory
{
    public int OtherIncomeCategoryId { get; set; }

    public string CategoryName { get; set; } = null!;

    public string? Description { get; set; }

    public enRecordStatus Status { get; set; }

    public virtual ICollection<OtherIncome> OtherIncomes { get; set; } = new List<OtherIncome>();
}
