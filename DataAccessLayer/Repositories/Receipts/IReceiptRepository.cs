using DataAccessLayer;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.Receipts.DTOs;

namespace RepositoryLayer.Repositories.Receipts
{
    public interface IReceiptRepository : IRepository<Receipt>
    {
        GetReceiptByAllocationIdResponse? GetReceiptByAllocationId(long receiptAllocationId);
    }
}
