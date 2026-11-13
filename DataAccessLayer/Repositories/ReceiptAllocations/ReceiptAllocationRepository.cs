using DataAccessLayer;
using DataAccessLayer.Entities;

namespace RepositoryLayer.Repositories.ReceiptAllocations
{
    public class ReceiptAllocationRepository : Repository<ReceiptAllocation>, IReceiptAllocationRepository
    {
        public ReceiptAllocationRepository(RealEstateDbContext context) : base(context)
        {
        }
    }
}
