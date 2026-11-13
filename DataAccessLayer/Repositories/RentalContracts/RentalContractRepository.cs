using DataAccessLayer;
using DataAccessLayer.Entities;

namespace RepositoryLayer.Repositories.RentalContracts
{
    public class RentalContractRepository : Repository<RentalContract>, IRentalContractRepository
    {
        public RentalContractRepository(RealEstateDbContext context) : base(context)
        {
        }
    }
}
