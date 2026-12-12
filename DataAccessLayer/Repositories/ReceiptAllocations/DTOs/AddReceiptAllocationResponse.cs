using DataAccessLayer.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.ReceiptAllocations.DTOs
{
    public class AddReceiptAllocationResponse:IsSuccessAddResponse
    { 
        public string? ReceiptNumber { get; set; }
    }
}
