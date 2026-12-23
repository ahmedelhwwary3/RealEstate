using DataAccessLayer.Repositories.ReceiptAllocations.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.ReceiptAllocations.DTOs
{
    public class GetReceiptAllocationPeriodRequest
    {
        public string? SearchText { get; set; }
        public enReceiptAllocationType? RecieptAllocationType { get; set; }
        public long? BuildingId { get; set; }
    }
}
