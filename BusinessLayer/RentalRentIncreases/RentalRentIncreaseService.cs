using RepositoryLayer.Repositories.RentalRentIncreases;

namespace BusinessLayer.RentalRentIncreases;

public class RentalRentIncreaseService : IRentalRentIncreaseService
{
    private readonly IRentalRentIncreaseRepository _repo;

    public RentalRentIncreaseService(IRentalRentIncreaseRepository repo)
    {
        _repo = repo;
    }
}
