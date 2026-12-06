using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Helpers;
using DataAccessLayer.Repositories.People;
using DataAccessLayer.Repositories.People.DTOs;
using System.Text.RegularExpressions;


namespace BusinessLayer.Person;

public class PersonService : IPersonService
{
    private readonly IPersonRepository _repo;

    public PersonService(IPersonRepository repo)
    {
        _repo = repo;
    }

    public async Task<IsSuccessAddResponse> AddAsync(AddPersonRequest request)
    {    
        if (string.IsNullOrEmpty(request.FullName) || string.IsNullOrEmpty(request.Phone))
        {
            return new IsSuccessAddResponse
            {
                IsSuccess = false,
                Message = "بيانات الإدخال غير صحيحة."
            };
        }

        if (!(Regex.IsMatch(request.Phone, GlobalFormats.Phone)
           ||
           (!string.IsNullOrEmpty(request.AlternatePhone) &&
           Regex.IsMatch(request.AlternatePhone, GlobalFormats.Phone))))
        {
            return new IsSuccessAddResponse
            {
                IsSuccess = false,
                Message = "رقم الهاتف غير صحيح."
            };
        }
        if (request.Phone == request.AlternatePhone)
        {
            return new IsSuccessAddResponse
            {
                IsSuccess = false,
                Message = "يجب أن يكون الرقم الأساسي مختلف عن الرقم البديل."
            };
        }

        var uniquePhoneResult = IsPhoneUnique(request.Phone);
        if (!uniquePhoneResult.IsSuccess)
        {
            return new IsSuccessAddResponse
            {
                IsSuccess = false,
                Message = uniquePhoneResult.Message
            };
        }
 
        if (!string.IsNullOrEmpty(request.NationalId))
        {
            var nationalIdCheck = IsNationalIdUnique(request.NationalId);
            if (!nationalIdCheck.IsSuccess)
            {
                return new IsSuccessAddResponse
                {
                    IsSuccess = false,
                    Message = nationalIdCheck.Message
                };
            }
        }

        var person = new DataAccessLayer.Entities.Person
        {
            CreatedAt = DateTime.UtcNow,
            FullName = request.FullName, 
            IsActive = true, 
            Address=request.Address,
            AlternatePhone=request.AlternatePhone,
            CreatedBy = request.CreatedByUserId,
            NationalId= request.NationalId,
            Notes= request.Notes,
            Phone = request.Phone 
        };

        await _repo.AddAsync(person);
        int rowsAffected = await _repo.SaveChangesAsync();
        return new IsSuccessAddResponse
        {
            IsSuccess = true,
            Message = "تم إضافة الشخص بنجاح.",
            Id = person.PersonId
        };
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

        _repo.Delete(person);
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

    public async Task<GetPersonByIdResponse?> GetByIdAsync(long personId)
    {
        return await _repo.GetByIdAsync(personId);
    }

    public async Task<GetPersonByIdResponse?> GetByNationalIdAsync(string nationalId) 
    {
        return await _repo.GetByNationalIdAsync(nationalId);
    }

    public async Task<GetPersonByIdResponse?> GetByPhoneAsync(string phone)
    {
        return await _repo.GetByPhoneAsync(phone);
    }

    public IsSuccessResponse IsNationalIdUnique(string nationalId, long? personId = null)
    {
        string uniqueMessage = "رقم الهوية الوطنية فريد.";
        string notUniqueMessage = "رقم الهوية الوطنية مستخدم بالفعل.";
        if (personId != null)
        {
            var person = _repo.Find(personId.Value);
            if (person == null)
                return new IsSuccessResponse
                {
                    IsSuccess = false,
                    Message = "الشخص غير موجود"
                };

            if (person.NationalId == nationalId)
                return new IsSuccessResponse
                {
                    IsSuccess = true,
                    Message = uniqueMessage
                };
        }
        bool unique = !_repo.ExistsByNationalId(nationalId);
        return new IsSuccessResponse
        {
            IsSuccess = unique,
            Message = unique ? uniqueMessage : notUniqueMessage
        }; 
    }

    public IsSuccessResponse IsPhoneUnique(string phone, long? personId = null)
    {
        string uniqueMessage = "رقم الهاتف فريد.";
        string notUniqueMessage = "رقم الهاتف مستخدم بالفعل.";
        if (personId != null)
        {
            var person = _repo.Find(personId.Value);
            if (person == null)
                return new IsSuccessResponse
                {
                    IsSuccess = false,
                    Message = "الشخص غير موجود"
                };

            if (person.Phone == phone)
                return new IsSuccessResponse
                {
                    IsSuccess = true,
                    Message = uniqueMessage
                };
        }
        bool unique = !_repo.ExistsByPhone(phone);
        return new IsSuccessResponse
        {
            IsSuccess = unique,
            Message = unique ? uniqueMessage : notUniqueMessage
        };
    }

    public async Task<List<SearchPeopleItemResponse>> SearchPeopleAsync(SearchPeopleRequest request)
    {
        return await _repo.SearchPeopleAsync(request);
    }

    public async Task<IsSuccessResponse> UpdateAsync(UpdatePersonRequest request)
    {
        if (string.IsNullOrEmpty(request.FullName) || string.IsNullOrEmpty(request.Phone))
        {
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "بيانات الإدخال غير صحيحة."
            };
        }

        if (!(Regex.IsMatch(request.Phone, GlobalFormats.Phone)
               ||
               (!string.IsNullOrEmpty(request.AlternatePhone) &&
               Regex.IsMatch(request.AlternatePhone, GlobalFormats.Phone))))
        {
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "رقم الهاتف غير صحيح."
            };
        }
        if (request.Phone == request.AlternatePhone)
        {
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "يجب أن يكون الرقم الأساسي مختلف عن الرقم البديل."
            };
        }

        var uniquePhoneResult = IsPhoneUnique(request.Phone, request.PersonId);
        if (!uniquePhoneResult.IsSuccess)
        {
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = uniquePhoneResult.Message
            };
        }

        if (!string.IsNullOrEmpty(request.NationalId))
        {
            var nationalIdCheck = IsNationalIdUnique(request.NationalId, request.PersonId);
            if (!nationalIdCheck.IsSuccess)
            {
                return new IsSuccessResponse
                {
                    IsSuccess = false,
                    Message = nationalIdCheck.Message
                };
            }
        }

        var person = await _repo.FindAsync(request.PersonId);
        if (person == null)
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "الشخص غير موجود."
            };

        person.ModifiedBy = request.CreatedByUserId;
        person.ModifiedAt = DateTime.UtcNow;
        person.FullName = request.FullName;
        person.IsActive = true;
        person.Address = request.Address;
        person.AlternatePhone = request.AlternatePhone;  
        person.Notes = request.Notes;
        person.Phone = request.Phone;
        person.NationalId = request.NationalId;
        int rowsAffected = await _repo.SaveChangesAsync();
        return new IsSuccessResponse
        {
            IsSuccess = true,
            Message = "تم تعديل الشخص بنجاح."
        };
    }
}
