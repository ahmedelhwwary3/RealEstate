using DataAccessLayer.Repositories.RentalContracts.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.RentalContracts.DTOs
{
    public class GetRentalContractActionDataResponse
    { 
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public DateOnly ContractDate { get; set; } 
        public string ApartmentNumber { get; set; }
        public string BuildingName { get; set; }
        public enRentalContractStatus Status { get; set; }

    }
}
