
using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.Apartments.DTOs;
using DataAccessLayer.Repositories.Expenses.DTOs; 
using RepositoryLayer.Repositories.Apartments;

namespace BusinessLayer.Apartment;

public class ApartmentService : IApartmentService
{
    private readonly IApartmentRepository _repo;

    public ApartmentService(IApartmentRepository repo)
    {
        _repo = repo;
    }

    public async Task<IsSuccessResponse> ChangeActivityStatusByIdAsync(long Id)
    {
        var apartment = await _repo.FindAsync(Id);
        if (apartment == null)
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "الشقة غير موجودة أو ربما تم حذفها بالفعل."
            };

        bool isActive = apartment.IsActive;
        string newStatus = isActive ? "تعطيل" : "تنشيط";
        apartment.IsActive = !isActive;
        int rowsAffected = await _repo.SaveChangesAsync();
        return new IsSuccessResponse { IsSuccess = true, Message = $"تم {newStatus} الشقة بنجاح." };
    }

    public async Task<IsSuccessResponse> DeleteByIdAsync(long Id)
    {
        var building = await _repo.FindAsync(Id);

        if (building == null)
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "الشقة غير موجودة أو ربما تم حذفها بالفعل."
            };

        _repo.DeleteAsync(building);
        try
        {
            int rowsAffected = await _repo.SaveChangesAsync();
        }
        catch
        {
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "فشل الحذف.الشقة مرتبطة بسجلات بالفعل."
            };
        }
        return new IsSuccessResponse
        {
            IsSuccess = true,
            Message = "تم حذف الشقة بنجاح."
        };
    }

    public async Task<List<LookupDTO>> GetBuildingApartmentsLookUpItemsAsync(long buildingId)
    {
        return await _repo.GetBuildingApartmentsLookUpItemsAsync(buildingId);
    }

    public async Task<List<ApartmentItemResponse>> SearchApartmentsAsync(SearchApartmentsRequest request)
    {
        return await _repo.SearchApartmentsAsync(request);
    }
}
