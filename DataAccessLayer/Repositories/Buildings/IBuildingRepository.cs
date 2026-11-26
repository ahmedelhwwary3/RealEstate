using DataAccessLayer;
using DataAccessLayer.DTOs;
using DataAccessLayer.Entities; 

namespace RepositoryLayer.Repositories.Buildings
{
    public interface IBuildingRepository : IRepository< Building>
    {
        Task<List<LookupDTO>> GetBuildingsLookUpAsync(); 
    }
}
