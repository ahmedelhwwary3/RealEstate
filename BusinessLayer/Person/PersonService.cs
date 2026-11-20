using DataAccessLayer.Repositories.People;
 

namespace BusinessLayer.Person;

public class PersonService : IPersonService
{
    private readonly IPersonRepository _repo;

    public PersonService(IPersonRepository repo)
    {
        _repo = repo;
    }
}
