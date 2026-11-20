 
using RepositoryLayer.Repositories.Apartments;

namespace BusinessLayer.Apartment;

public class ApartmentService : IApartmentService
{
    private readonly IApartmentRepository _repo;

    public ApartmentService(IApartmentRepository repo)
    {
        _repo = repo;
    }
}
