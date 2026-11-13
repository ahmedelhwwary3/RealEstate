using DataAccessLayer;
using DataAccessLayer.Entities;

namespace RepositoryLayer.Repositories.SalesContracts
{
    public class SalesContractRepository : Repository<SalesContract>, ISalesContractRepository
    {
        public SalesContractRepository(RealEstateDbContext context) : base(context)
        {
        }
    }
}
