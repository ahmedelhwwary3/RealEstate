using Azure.Core;
using DataAccessLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.RentalContracts.DTOs
{
    public class AddRentalContractRequest
    {
        public long UserId { get; set; } 
        public long ApartmentId { get; set; }
        public string? Notes { get; set; }
        public long PersonId { get; set; }
        /// <summary>
        /// may not deliver when adding in the same day
        /// </summary>
        public DateOnly? DeliveryDate { get; set; }
        public DateOnly  StartDate { get; set; } 
        public DateOnly ContractDate { get; set; }
        /// <summary>
        /// may be at the end of month or start
        /// </summary>
        public DateOnly FirstDueDate { get; set; }
        public decimal RentAmount { get; set; }
        public decimal SecurityDepositAgreed { get; set; } = 0;
        public int DurationMonths { get; set; }  
    }
}
