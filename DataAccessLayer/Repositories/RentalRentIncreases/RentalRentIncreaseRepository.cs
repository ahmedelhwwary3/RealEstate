using DataAccessLayer;
using DataAccessLayer.Entities;

namespace RepositoryLayer.Repositories.RentalRentIncreases
{
    public class RentalRentIncreaseRepository : Repository<RentalRentIncrease>, IRentalRentIncreaseRepository
    {
        public RentalRentIncreaseRepository(RealEstateDbContext context) : base(context)
        {
        }
    }
}
