using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.ReceiptAllocations.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.ReceiptAllocations.DTOs
{
    public class RecieptItemResponse
    {
        public long ReceiptAllocationId { get; set; }
        public long PersonId { get; set; }
        public long BuildingId { get; set; }
        public long ApartmentId { get; set; }
         
        public DateOnly ReceiptDate { get; set; }
        public enReceiptAllocationType AllocationType { get; set; }
        public decimal Amount { get; set; }

        public string FullName { get; set; }
        public string BuildingName { get; set; }
        public string ReceiptNumber { get; set; }
        public string ApartmentNumber { get; set; }
    }
}
