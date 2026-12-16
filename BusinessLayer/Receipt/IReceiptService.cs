using DataAccessLayer.Repositories.Receipts.DTOs;

namespace BusinessLayer.Receipt;

public interface IReceiptService
{
    GetReceiptByAllocationIdResponse? GetReceiptByAllocationId(long receiptAllocationId);
}
