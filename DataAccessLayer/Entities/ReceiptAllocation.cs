using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class ReceiptAllocation
{
    public long ReceiptAllocationId { get; set; }

    public long ReceiptId { get; set; }

    public byte AllocationType { get; set; }

    public long? SalesContractId { get; set; }

    public long? SaleInstallmentId { get; set; }

    public long? SaleAdditionalPaymentId { get; set; }

    public long? RentalContractId { get; set; }

    public long? RentalInstallmentId { get; set; }

    public decimal AllocatedAmount { get; set; }

    public virtual Receipt Receipt { get; set; } = null!;

    public virtual RentalContract? RentalContract { get; set; }

    public virtual RentalInstallment? RentalInstallment { get; set; }

    public virtual SaleAdditionalPayment? SaleAdditionalPayment { get; set; }

    public virtual SaleInstallment? SaleInstallment { get; set; }

    public virtual SalesContract? SalesContract { get; set; }
}
