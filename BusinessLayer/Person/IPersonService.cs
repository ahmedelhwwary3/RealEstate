using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.People.DTOs;

namespace BusinessLayer.Person;

public interface IPersonService
{
    List<SearchPeopleItemResponse> SearchPeople(SearchPeopleRequest request);
    IsSuccessResponse DeleteById(long personId);
    IsSuccessResponse ChangeActivityStatus(long personId );
    GetPersonByIdResponse? GetById (long personId);
    GetPersonByIdResponse? GetByNationalId(string nationalId);
    GetPersonByIdResponse? GetByPhone(string phone);
    IsSuccessResponse Update(UpdatePersonRequest request);
    IsSuccessAddResponse Add(AddPersonRequest request);
    IsSuccessResponse IsNationalIdUnique(string nationalId, long?  personId=null);
    IsSuccessResponse IsPhoneUnique(string phone, long? personId = null);
}
