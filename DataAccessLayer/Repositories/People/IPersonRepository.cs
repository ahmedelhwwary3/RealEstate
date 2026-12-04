using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.People.DTOs;

namespace DataAccessLayer.Repositories.People
{
    public interface IPersonRepository : IRepository< Person>
    {
        Task<List<SearchPeopleItemResponse>> SearchPeopleAsync(SearchPeopleRequest request);
        Task<GetPersonByIdResponse?> GetByIdAsync(long personId);
        bool ExistsByNationalId(string nationalId);
        Task<GetPersonByIdResponse?> GetByNationalIdAsync(string nationalId);
        Task<GetPersonByIdResponse?> GetByPhoneAsync(string phone);
    }
}
