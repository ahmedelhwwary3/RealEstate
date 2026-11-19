using DataAccessLayer;
using DataAccessLayer.Entities;

namespace RepositoryLayer.Repositories.SupplierPaymentAllocations
{
    public class SupplierPaymentAllocationRepository : Repository<SupplierPaymentAllocation>, ISupplierPaymentAllocationRepository
    {
        public SupplierPaymentAllocationRepository(RealEstateDbContext context) : base(context)
        {
        }
    }
}
