using DataAccessLayer.Repositories.ReceiptAllocations.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.ReceiptAllocations.DTOs
{
    public class SearchRecieptRequest
    {
        public string? SearchText { get; set; }
        public long? BuildingId { get; set; }
        public enReceiptAllocationType? RecieptAllocationType { get; set; }
        public DateOnly? MinDate { get; set; }
        public DateOnly? MaxDate { get; set; }
    }
}
