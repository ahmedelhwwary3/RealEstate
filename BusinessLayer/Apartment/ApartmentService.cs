
using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.Expenses.DTOs; 
using RepositoryLayer.Repositories.Apartments;

namespace BusinessLayer.Apartment;

public class ApartmentService : IApartmentService
{
    private readonly IApartmentRepository _repo;

    public ApartmentService(IApartmentRepository repo)
    {
        _repo = repo;
    }

   

    public async Task<List<LookupDTO>> GetBuildingApartmentsLookUpItemsAsync(long buildingId)
    {
        return await _repo.GetBuildingApartmentsLookUpItemsAsync(buildingId);
    }
}
