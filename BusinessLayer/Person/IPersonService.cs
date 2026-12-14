using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.People.DTOs;

namespace BusinessLayer.Person;

public interface IPersonService
{
    Task<List<SearchPeopleItemResponse>> SearchPeopleAsync(SearchPeopleRequest request);
    Task<IsSuccessResponse> DeleteByIdAsync(long personId);
    Task<IsSuccessResponse> ChangeActivityStatusAsync(long personId ); 
    GetPersonByIdResponse? GetById (long personId);
    GetPersonByIdResponse? GetByNationalId(string nationalId);
    GetPersonByIdResponse? GetByPhone(string phone);
    Task<IsSuccessResponse> UpdateAsync(UpdatePersonRequest request);
    Task<IsSuccessAddResponse> AddAsync(AddPersonRequest request);
    IsSuccessResponse IsNationalIdUnique(string nationalId, long?  personId=null);
    IsSuccessResponse IsPhoneUnique(string phone, long? personId = null);
}
