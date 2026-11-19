using DataAccessLayer.Repositories.Person;

namespace BusinessLayer.People;

public class PersonService : IPersonService
{
    private readonly IPersonRepository _repo;

    public PersonService(IPersonRepository repo)
    {
        _repo = repo;
    }
}
