
using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Enums;
using DataAccessLayer.Repositories.Apartments.DTOs;
using DataAccessLayer.Repositories.Expenses.DTOs;
using DataAccessLayer.Repositories.ReceiptAllocations.DTOs;
using DataAccessLayer.Repositories.ReceiptAllocations.Enums;
using RepositoryLayer.Repositories.Apartments;

namespace BusinessLayer.Apartment;

public class ApartmentService : IApartmentService
{
    private readonly IApartmentRepository _repo;

    public ApartmentService(IApartmentRepository repo)
    {
        _repo = repo;
    }

    public async Task<IsSuccessAddResponse> AddAsync(AddApartmentRequest request)
    {
        if (string.IsNullOrEmpty(request.ApartmentNumber) ||request.Area<50 || request.BathroomCounts<1 || request.RoomsCount<2)
            return new IsSuccessAddResponse
            {
                IsSuccess = false,
                Message = "بيانات الإدخال غير صحيحة."
            };

        var apartment = new DataAccessLayer.Entities.Apartment
        { 
            ConstructionStatus = request.ConstructionStatus, 
            CreatedAt = DateTime.UtcNow,
            ApartmentNumber=request.ApartmentNumber,
            Area=request.Area,
            IsActive=request.IsActive,
            BathroomsCount=request.BathroomCounts,
            RoomsCount =request.RoomsCount, 
            CreatedBy=request.UserId,
            FinishingType=request.FinishingType,
            FloorNumber=request.FloorNumber,
            Notes=request.Notes,
            BuildingId=request.BuildingId 
        };

        await _repo.AddAsync(apartment);
        int rowsAffected = await _repo.SaveChangesAsync();
        return new IsSuccessAddResponse
        {
            Id = apartment.ApartmentId,
            IsSuccess = true,
            Message = "تم إضافة الشقة بنجاح."
        };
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

        _repo.Delete(building);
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

    public IsSuccessResponse IsUniqueByApartmentNumber(string apartmentNumber, long buildingId, long? apartmentId = null)
    {
        if (apartmentId != null)
        {
            var apartment = _repo.Find(apartmentId.Value);
            if(apartment==null)
                return new IsSuccessResponse
                {
                    IsSuccess = false,
                    Message = "الشقة غير موجودة"
                };

            if (apartment.ApartmentNumber == apartmentNumber)
                return new IsSuccessResponse
                {
                    IsSuccess = true,
                    Message = "لا توجد شقة بهذا الرقم."
                };
        }
        bool unique = !_repo.ExistsByApartmentNumber(apartmentNumber, buildingId);
        return new IsSuccessResponse
        {
            IsSuccess = unique,
            Message = unique ? "توجد شقة بهذا الرقم بالفعل." : "لا توجد شقة بهذا الرقم."
        };
    }

    public async Task<GetApartmentByIdResponse?> GetApartmentByIdAsync(long Id)
    {
        return await _repo.GetApartmentByIdAsync(Id);
    }

    public async Task<List<LookupDTO>> GetBuildingApartmentsLookUpItemsAsync(long buildingId)
    {
        return await _repo.GetBuildingApartmentsLookUpItemsAsync(buildingId);
    }

    public async Task<List<ApartmentItemResponse>> SearchApartmentsAsync(SearchApartmentsRequest request)
    {
        return await _repo.SearchApartmentsAsync(request);
    }

    public async Task<IsSuccessResponse> UpdateAsync(UpdateApartmentRequest request)
    {
        if (string.IsNullOrEmpty(request.ApartmentNumber) || request.Area < 50 || request.BathroomCounts < 1 || request.RoomsCount < 2)
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "بيانات الإدخال غير صحيحة."
            };

        var apartment = await _repo.FindAsync(request.ApartmentId);
        apartment.ConstructionStatus = request.ConstructionStatus; 
        apartment.ApartmentNumber = request.ApartmentNumber;
        apartment.Area = request.Area;
        apartment.IsActive = request.IsActive;
        apartment.BathroomsCount = request.BathroomCounts;
        apartment.RoomsCount = request.RoomsCount;
        apartment.CreatedBy = request.UserId;
        apartment.FinishingType = request.FinishingType;
        apartment.FloorNumber = request.FloorNumber;
        apartment.Notes = request.Notes; 
        apartment.ModifiedAt = DateTime.UtcNow;
        apartment.ModifiedBy = request.UserId; 


        int rowsAffected = await _repo.SaveChangesAsync();
        return new IsSuccessResponse
        {
            IsSuccess = true,
            Message = "تم تعديل الشقة بنجاح."
        };
    }

    public async Task<GetDetailsResponse?> GetDetailsAsync(long Id)
    {
        return await _repo.GetDetailsAsync(Id);
    }

    public async Task<List<LookupDTO>> GetAvailableApartmentsLookUpItemsAsync(long buildingId)
    {
        return await _repo.GetAvailableApartmentsLookUpItemsAsync(buildingId);
    }

    public async Task<List<LookupDTO>> GetBlockedApartmentsLookUpItemsAsync(long buildingId,long personId)
    {
        return await _repo.GetUnpaidContractApartmentsLookUpItemsAsync(buildingId, personId);
    }

    public async Task<GetAllocationTypeResponse?> GetAllocationTypeAsync(long apartmentId)
    {
        return await _repo.GetAllocationTypeAsync(apartmentId);
    }
}
