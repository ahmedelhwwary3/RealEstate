using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.People.DTOs;

namespace BusinessLayer.Person;

public interface IPersonService
{
    Task<List<SearchPeopleItemResponse>> SearchPeopleAsync(SearchPeopleRequest request);
    Task<IsSuccessResponse> DeleteByIdAsync(long personId);
    Task<IsSuccessResponse> ChangeActivityStatusAsync(long personId );
}
