using DataAccessLayer.Repositories.RentalContracts.Enums;
using DataAccessLayer.Repositories.RentalInstallments.DTOs;
using DataAccessLayer.Repositories.SaleInstallments.DTOs;
using DataAccessLayer.Repositories.SalesContracts.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.RentalContracts.DTOs
{
    public class GetRentalContractWithInstallmentsResponse
    {
        public List<RentalContractInstallmentItemResponse> Installments { get; set; } = new List<RentalContractInstallmentItemResponse>();

        public string ApartmentNumber { get; set; }
        public string BuildingName { get; set; }
        public long ApartmentId { get; set; }
        public long BuildingId { get; set; }
        public decimal TotalDueAmount { get; set; }
        public DateOnly ContractDate { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public DateOnly? ActualTerminationDate { get; set; }
        public DateOnly? DeliveryDate { get; set; }
        public DateOnly? DepositSettlementDate { get; set; }
        public DateOnly  FirstDueDate { get; set; }
        public DateOnly? ReturnDate { get; set; }
        public string CustomerName { get; set; }
        public int DurationMonths { get; set; }
        public decimal? DepositRefundedAmount { get; set; }
        public decimal RentAmount { get; set; }
        public decimal TotalPaid { get; set; }
        public enRentalContractStatus Status { get; set; }
        public decimal RemaingAmount => TotalDueAmount - TotalPaid;
        public decimal SecurityDepositAgreed { get; set; }
        public string? Notes { get; set; } 

    }
}
