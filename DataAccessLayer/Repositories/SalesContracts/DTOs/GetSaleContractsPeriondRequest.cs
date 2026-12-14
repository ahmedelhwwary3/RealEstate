using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DataAccessLayer.Repositories.SalesContracts.DTOs
{
    public class GetSaleContractsPeriondRequest
    {
        public long? BuildingId { get; set; }
        public string SearchText { get; set; }
    }
}
