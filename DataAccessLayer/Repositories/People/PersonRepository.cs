 

namespace DataAccessLayer.Repositories.People
{
    public class PersonRepository : Repository< Entities.Person>, IPersonRepository
    {
        public PersonRepository(RealEstateDbContext context) : base(context)
        {
        }
    }
}
