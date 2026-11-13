using DataAccessLayer;
using DataAccessLayer.Entities;

namespace RepositoryLayer.Repositories.People
{
    public class PersonRepository : Repository<Person>, IPersonRepository
    {
        public PersonRepository(RealEstateDbContext context) : base(context)
        {
        }
    }
}
