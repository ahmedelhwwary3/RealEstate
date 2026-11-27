using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.Expenses.DTOs;

namespace BusinessLayer.Apartment;

public interface IApartmentService
{
    Task<List<LookupDTO>> GetBuildingApartmentsLookUpItemsAsync(long buildingId);
    
}
