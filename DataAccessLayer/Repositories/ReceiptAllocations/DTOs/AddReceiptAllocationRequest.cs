using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.ReceiptAllocations.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.ReceiptAllocations.DTOs
{
    public class AddReceiptAllocationRequest
    {
        public long UserId { get; set; }
        public long ApartmentId { get; set; }
        public long PersonId { get; set; }

        public enReceiptAllocationType AllocationType { get; set; }
        public decimal Amount { get; set; }

        public string Notes { get; set; }
        public DateOnly ReceiptDate { get; set; }
    }
}
