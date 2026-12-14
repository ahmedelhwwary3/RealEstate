using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.People.DTOs;

namespace DataAccessLayer.Repositories.People
{
    public interface IPersonRepository : IRepository< Person>
    {
        Task<List<SearchPeopleItemResponse>> SearchPeopleAsync(SearchPeopleRequest request); 
        GetPersonByIdResponse? GetById(long personId);
        bool ExistsByNationalId(string nationalId);
        bool ExistsByPhone(string phone);
        GetPersonByIdResponse? GetByNationalId(string nationalId);
        GetPersonByIdResponse? GetByPhone(string phone);  

    }
}
