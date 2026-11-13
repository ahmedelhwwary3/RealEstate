using DataAccessLayer;
using DataAccessLayer.Entities;

namespace RepositoryLayer.Repositories.RentalInstallments
{
    public class RentalInstallmentRepository : Repository<RentalInstallment>, IRentalInstallmentRepository
    {
        public RentalInstallmentRepository(RealEstateDbContext context) : base(context)
        {
        }
    }
}
