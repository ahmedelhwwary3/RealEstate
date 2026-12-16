using DataAccessLayer.Repositories.ReceiptAllocations.Enums;
using DataAccessLayer.Repositories.SalesContracts.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Receipts.DTOs
{
    public class GetReceiptByAllocationIdResponse
    {
        public enReceiptAllocationType AllocationType { get; set; }

        public decimal Amount { get; set; }

        public long ApartmentId { get; set; }

        public long PersonId { get; set; }

        public string ApartmentNumber { get; set; }

        public string BuildingName { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string? Notes { get; set; }

        public DateOnly ReceiptDate { get; set; }

        public string ReceiptNumber { get; set; } = string.Empty;

        public long? RentalContractId { get; set; }

        public long? SalesContractId { get; set; }

        public enContractType ContractType => RentalContractId.HasValue ? enContractType.Rental : enContractType.Sale;
    }
}
