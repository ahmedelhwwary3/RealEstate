using DataAccessLayer;
using DataAccessLayer.Entities;

namespace RepositoryLayer.Repositories.SaleAdditionalPayments
{
    public class SaleAdditionalPaymentRepository : Repository<SaleAdditionalPayment>, ISaleAdditionalPaymentRepository
    {
        public SaleAdditionalPaymentRepository(RealEstateDbContext context) : base(context)
        {
        }
    }
}
