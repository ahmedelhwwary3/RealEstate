using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.RentalContracts.DTOs
{
    public class GetRentalContractByIdResponse
    { 
        public bool IsDelivered { get; set; }
        public long BuildingId { get; set; }

        public DateOnly ContractDate { get; set; }

        public long ApartmentId { get; set; } 

        public DateOnly StartDate { get; set; }

        public int DurationMonths { get; set; }

        public DateOnly EndDate { get; set; }

        public decimal RentAmount { get; set; }

        public DateOnly FirstDueDate { get; set; }

        public decimal SecurityDepositAgreed { get; set; } 

        public string? Notes { get; set; }
    }
}
