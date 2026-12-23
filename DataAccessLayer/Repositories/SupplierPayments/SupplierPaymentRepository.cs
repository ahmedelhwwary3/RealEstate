using DataAccessLayer;
using DataAccessLayer.Entities;

namespace RepositoryLayer.Repositories.SupplierPayments
{
    public class SupplierPaymentRepository : Repository<SupplierPayment>, ISupplierPaymentRepository
    {
        public SupplierPaymentRepository(RealEstateDbContext context) : base(context)
        {
        }


    }
}
