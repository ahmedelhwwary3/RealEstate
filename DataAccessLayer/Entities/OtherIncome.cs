using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class OtherIncome
{
    public long OtherIncomeId { get; set; }

    public string IncomeNumber { get; set; } = null!;

    public DateOnly IncomeDate { get; set; }

    public int OtherIncomeCategoryId { get; set; }

    public long? BuildingId { get; set; }

    public decimal Amount { get; set; }

    public string Description { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public long CreatedBy { get; set; }

    public virtual Building? Building { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual OtherIncomeCategory OtherIncomeCategory { get; set; } = null!;
}
