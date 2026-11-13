using DataAccessLayer;
using DataAccessLayer.Entities;

namespace RepositoryLayer.Repositories.SaleInstallments
{
    public class SaleInstallmentRepository : Repository<SaleInstallment>, ISaleInstallmentRepository
    {
        public SaleInstallmentRepository(RealEstateDbContext context) : base(context)
        {
        }
    }
}
