using DataAccessLayer;
using DataAccessLayer.Entities;

namespace RepositoryLayer.Repositories.Apartments
{
    public class ApartmentRepository : Repository<Apartment>, IApartmentRepository
    {
        public ApartmentRepository(RealEstateDbContext context) : base(context)
        {
        }
    }
}
