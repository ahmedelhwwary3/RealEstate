 
using RepositoryLayer.Repositories.Receipts;

namespace BusinessLayer.Receipt;

public class ReceiptService : IReceiptService
{
    private readonly IReceiptRepository _repo;

    public ReceiptService(IReceiptRepository repo)
    {
        _repo = repo;
    }
}
