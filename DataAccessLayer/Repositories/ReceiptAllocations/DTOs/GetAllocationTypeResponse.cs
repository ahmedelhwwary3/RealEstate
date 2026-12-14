using DataAccessLayer.Repositories.ReceiptAllocations.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DataAccessLayer.Repositories.ReceiptAllocations.DTOs
{
    public class GetAllocationTypeResponse
    {
        public enReceiptAllocationType AllocationType { get; set; }
        public decimal RemainingAmount { get; set; }
    }
}
