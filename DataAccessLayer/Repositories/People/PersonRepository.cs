 

namespace DataAccessLayer.Repositories.People
{
    public class PersonRepository : Repository<DataAccessLayer.Entities.Person>, IPersonRepository
    {
        public PersonRepository(RealEstateDbContext context) : base(context)
        {
        }
    }
}
