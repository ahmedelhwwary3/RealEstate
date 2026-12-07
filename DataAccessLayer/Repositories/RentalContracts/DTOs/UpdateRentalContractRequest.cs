using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.RentalContracts.DTOs
{
    public class UpdateRentalContractRequest
    {
        public long RentalContractId { get; set; }
        public long UserId { get; set; } 
        public string? Notes { get; set; } 
        /// <summary>
        /// may not deliver when adding in the same day
        /// </summary>
        public DateOnly? DeliveryDate { get; set; }  
        /// <summary>
        /// may be at the end of month or start
        /// </summary>
        public DateOnly FirstDueDate { get; set; }   
        public DateOnly StartDate { get; set; }

        public DateOnly? ActualTerminationDate { get; set; } 
        public DateOnly? ReturnDate { get; set; }
        public DateOnly? DepositSettlementDate { get; set; }
        public decimal? DepositRefundedAmount { get; set; }

    }
}
