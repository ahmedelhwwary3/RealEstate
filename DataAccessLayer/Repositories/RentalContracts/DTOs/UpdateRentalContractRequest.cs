using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DataAccessLayer.Repositories.RentalContracts.DTOs
{
    public class UpdateRentalContractRequest
    {
        public long RentalContractId { get; set; }
        public long UserId { get; set; } 
        public string? Notes { get; set; }  
        /// <summary>
        /// may be at the end of month or start
        /// </summary>
        public DateOnly FirstDueDate { get; set; }   
        public DateOnly StartDate { get; set; } 
        public DateOnly ContractDate { get; set; }

    }
}
