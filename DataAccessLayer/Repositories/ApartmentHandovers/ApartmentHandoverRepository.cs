using DataAccessLayer;
using DataAccessLayer.Entities;

namespace RepositoryLayer.Repositories.ApartmentHandovers
{
    public class ApartmentHandoverRepository : Repository<ApartmentHandover>, IApartmentHandoverRepository
    {
        public ApartmentHandoverRepository(RealEstateDbContext context) : base(context)
        {
        }
    }
}
