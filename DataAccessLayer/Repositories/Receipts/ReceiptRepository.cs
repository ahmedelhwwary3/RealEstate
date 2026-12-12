using DataAccessLayer;
using DataAccessLayer.Entities; 

namespace RepositoryLayer.Repositories.Receipts
{
    public class ReceiptRepository : Repository<Receipt>, IReceiptRepository
    {
        public ReceiptRepository(RealEstateDbContext context) : base(context)
        {
        }
         
    }
}
