
using DataAccessLayer.Repositories.Receipts.DTOs;
using RepositoryLayer.Repositories.Receipts;

namespace BusinessLayer.Receipt;

public class ReceiptService : IReceiptService
{
    private readonly IReceiptRepository _repo;

    public ReceiptService(IReceiptRepository repo)
    {
        _repo = repo;
    }

    public GetReceiptByAllocationIdResponse? GetReceiptByAllocationId(long receiptAllocationId)
    {
        return _repo.GetReceiptByAllocationId(receiptAllocationId);
    }
}
