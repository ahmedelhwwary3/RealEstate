using DataAccessLayer.Enums;
using DataAccessLayer.Repositories.RentalContracts.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.RentalContracts.DTOs
{
    public class SearchRentalInstallmentsRequest
    { 
        public string SearchText { get; set; }
        public enRentalContractStatus? ContractStatus { get; set; }
        public long? BuildingId { get; set; }
    }
}
