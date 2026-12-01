using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.People;
using DataAccessLayer.Repositories.People.DTOs;


namespace BusinessLayer.Person;

public class PersonService : IPersonService
{
    private readonly IPersonRepository _repo;

    public PersonService(IPersonRepository repo)
    {
        _repo = repo;
    }

    public async Task<IsSuccessResponse> ChangeActivityStatusAsync(long personId)
    {
        var person = await _repo.FindAsync(personId);
        if (person == null)
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "الشخص غير موجود أو ربما تم حذفه بالفعل."
            };

        bool isActive = person.IsActive;
        string newStatus = isActive ? "تعطيل" : "تنشيط";
        person.IsActive = !isActive;
        int rowsAffected = await _repo.SaveChangesAsync();
        return new IsSuccessResponse { IsSuccess = true, Message = $"تم {newStatus} الشخص بنجاح." };
    }

    public async Task<IsSuccessResponse> DeleteByIdAsync(long personId)
    {
        var person = await _repo.FindAsync(personId);
          
        if (person == null)
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "الشخص غير موجود أو ربما تم حذفه بالفعل."
            };

        _repo.DeleteAsync(person);
        try
        {
            int rowsAffected = await _repo.SaveChangesAsync();
        }
        catch
        {
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "فشل الحذف.الشخص مرتبط بسجلات بالفعل."
            };
        }
        return new IsSuccessResponse
        {
            IsSuccess = true,
            Message = "تم حذف الشخص بنجاح."
        };
    }

    public async Task<List<SearchPeopleItemResponse>> SearchPeopleAsync(SearchPeopleRequest request)
    {
        return await _repo.SearchPeopleAsync(request);
    }
}
