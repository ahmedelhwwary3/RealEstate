using DataAccessLayer;
using DataAccessLayer.Entities;

namespace RepositoryLayer.Repositories.CustomerRefunds
{
    public class CustomerRefundRepository : Repository<CustomerRefund>, ICustomerRefundRepository
    {
        public CustomerRefundRepository(RealEstateDbContext context) : base(context)
        {
        }
    }
}
