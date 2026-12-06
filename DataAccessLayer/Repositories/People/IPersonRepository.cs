using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.People.DTOs;

namespace DataAccessLayer.Repositories.People
{
    public interface IPersonRepository : IRepository< Person>
    {
        Task<List<SearchPeopleItemResponse>> SearchPeopleAsync(SearchPeopleRequest request);
        Task<GetPersonByIdResponse?> GetByIdAsync(long personId);
        bool ExistsByNationalId(string nationalId);
        bool ExistsByPhone(string phone);
        Task<GetPersonByIdResponse?> GetByNationalIdAsync(string nationalId);
        Task<GetPersonByIdResponse?> GetByPhoneAsync(string phone);  

    }
}
