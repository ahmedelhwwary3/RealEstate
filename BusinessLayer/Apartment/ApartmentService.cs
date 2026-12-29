
using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Enums;
using DataAccessLayer.Repositories.Apartments.DTOs;
using DataAccessLayer.Repositories.Expenses.DTOs;
using DataAccessLayer.Repositories.ReceiptAllocations.DTOs;
using DataAccessLayer.Repositories.ReceiptAllocations.Enums;
using DataAccessLayer.Repositories.Users;
using DataAccessLayer.Repositories.Users.Enums;
using RepositoryLayer.Repositories.Apartments;
using RepositoryLayer.Repositories.Buildings;

namespace BusinessLayer.Apartment;

public class ApartmentService : IApartmentService
{
    private readonly IApartmentRepository _repo;
    private readonly IBuildingRepository _buildingRepo;
    private readonly IUserRepository _userRepo;

    public ApartmentService(
        IApartmentRepository repo,
        IBuildingRepository buildingRepo,
        IUserRepository userRepo)
    {
        _repo = repo;
        _buildingRepo = buildingRepo;
        _userRepo = userRepo;
    }

    public IsSuccessAddResponse Add(AddApartmentRequest request)
    {
        if (string.IsNullOrEmpty(request.ApartmentNumber) ||request.Area<50 || request.BathroomCounts<1 || request.RoomsCount<2)
            return new IsSuccessAddResponse
            {
                IsSuccess = false,
                Message = "بيانات الإدخال غير صحيحة."
            };

        bool isBuildingActive = _buildingRepo.IsActive(request.BuildingId);
        if (!isBuildingActive)
        {
            return new IsSuccessAddResponse
            {
                IsSuccess = false,
                Message = "فشل إضافة الشقة.المبنى المرتبط بها غير نشط."
            };
        }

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

        _repo.Add(apartment);
        int rowsAffected = _repo.SaveChanges();
        return new IsSuccessAddResponse
        {
            Id = apartment.ApartmentId,
            IsSuccess = true,
            Message = "تم إضافة الشقة بنجاح."
        };
    }

    public IsSuccessResponse ChangeActivityStatusById(long Id)
    {
        var apartment = _repo.Find(Id);
        if (apartment == null)
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "الشقة غير موجودة أو ربما تم حذفها بالفعل."
            };

        bool isActive = apartment.IsActive;
        string newStatus = isActive ? "تعطيل" : "تنشيط";
        apartment.IsActive = !isActive;
        int rowsAffected = _repo.SaveChanges();
        return new IsSuccessResponse { IsSuccess = true, Message = $"تم {newStatus} الشقة بنجاح." };
    }

    public IsSuccessResponse DeleteById(long Id,long userId)
    {
        bool isAdmin = _userRepo.GetUserType(userId) == enUserType.Admin;
        if (!isAdmin)
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "فشل الحذف.المستخدم الحالي لا يملك صلاحية الحذف."
            };
        var building = _repo.Find(Id);

        if (building == null)
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "الشقة غير موجودة أو ربما تم حذفها بالفعل."
            };

        _repo.Delete(building);
        try
        {
            int rowsAffected = _repo.SaveChanges();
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
        if (apartmentId.HasValue)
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
                    IsSuccess = true 
                };
        }
        bool unique = !_repo.ExistsInBuilidingByApartmentNumber(apartmentNumber, buildingId);
        return new IsSuccessResponse
        {
            IsSuccess = unique,
            Message = unique ? "توجد شقة بهذا الرقم بالفعل." : "لا توجد شقة بهذا الرقم."
        };
    }

    public GetApartmentByIdResponse? GetApartmentById(long Id)
    {
        return _repo.GetApartmentById(Id);
    }

    public List<LookupDTO> GetBuildingApartmentsLookUpItems(long? buildingId=null)
    {
        return _repo.GetBuildingApartmentsLookUpItems(buildingId);
    }

    public List<ApartmentItemResponse> SearchApartments(SearchApartmentsRequest request)
    {
        return _repo.SearchApartments(request);
    }

    public IsSuccessResponse Update(UpdateApartmentRequest request)
    {
        if (string.IsNullOrEmpty(request.ApartmentNumber) || request.Area < 50 || request.BathroomCounts < 1 || request.RoomsCount < 2)
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "بيانات الإدخال غير صحيحة."
            };

        var apartment = _repo.Find(request.ApartmentId);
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


        int rowsAffected = _repo.SaveChanges();
        return new IsSuccessResponse
        {
            IsSuccess = true,
            Message = "تم تعديل الشقة بنجاح."
        };
    }

    public GetDetailsResponse? GetDetails(long Id)
    {
        return _repo.GetDetails(Id);
    }

    public List<LookupDTO> GetAvailableApartmentsLookUpItems(long buildingId)
    {
        return _repo.GetAvailableApartmentsLookUpItems(buildingId);
    }

    public List<LookupDTO> GetBlockedApartmentsLookUpItems(long buildingId,long personId)
    {
        return _repo.GetUnpaidContractApartmentsLookUpItems(buildingId, personId);
    }

    public GetAllocationTypeResponse? GetAllocationType(long apartmentId)
    {
        return _repo.GetAllocationType(apartmentId);
    }

    public decimal? GetArea(long apartmentId)
    {
        return _repo.GetArea(apartmentId); 
    }
}
