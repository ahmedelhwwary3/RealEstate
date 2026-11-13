using RepositoryLayer.Repositories.ApartmentHandovers;

namespace BusinessLayer.ApartmentHandovers;

public class ApartmentHandoverService : IApartmentHandoverService
{
    private readonly IApartmentHandoverRepository _repo;

    public ApartmentHandoverService(IApartmentHandoverRepository repo)
    {
        _repo = repo;
    }
}
