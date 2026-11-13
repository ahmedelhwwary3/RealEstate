using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class RentalRentIncrease
{
    public long RentalRentIncreaseId { get; set; }

    public long RentalContractId { get; set; }

    public decimal PreviousRentAmount { get; set; }

    public decimal NewRentAmount { get; set; }

    public DateOnly EffectiveDate { get; set; }

    public DateTime CreatedAt { get; set; }

    public long CreatedBy { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual RentalContract RentalContract { get; set; } = null!;
}
