using DataAccessLayer;
using DataAccessLayer.Entities;

namespace RepositoryLayer.Repositories.RentalDepositSettlements
{
    public class RentalDepositSettlementRepository : Repository<RentalDepositSettlement>, IRentalDepositSettlementRepository
    {
        public RentalDepositSettlementRepository(RealEstateDbContext context) : base(context)
        {
        }
    }
}
