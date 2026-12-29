
using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Enums;
using DataAccessLayer.Repositories.Buildings.DTOs;
using DataAccessLayer.Repositories.Reports.DTOs;
using DataAccessLayer.Repositories.Users;
using DataAccessLayer.Repositories.Users.Enums;
using RepositoryLayer.Repositories.Buildings; 

namespace BusinessLayer.Building;

public class BuildingService : IBuildingService
{
    private readonly IBuildingRepository _repo;
    private readonly IUserRepository _userRepo ;

    public BuildingService(IBuildingRepository repo,IUserRepository userRepo)
    {
        _repo = repo;
        _userRepo = userRepo;
    }

    public IsSuccessAddResponse Add(AddBuildingRequest request)
    {
        if (string.IsNullOrEmpty(request.Address)||string.IsNullOrEmpty(request.BuildingName) )
            return new IsSuccessAddResponse
            {
                IsSuccess = false,
                Message = "يجب إدخال اسم المبنى و العنوان."
            };
         
        var building = new DataAccessLayer.Entities.Building
        {
            Address = request.Address,
            FloorsCount=request.FloorsCount,
            IsActive = request.IsActive,
            BuildingName = request.BuildingName,
            ConstructionDate = request.ConstructionDate,
            ConstructionStatus = request.ConstructionStatus,
            Notes = request.Notes,
            CreatedBy = request.UserId,
            CreatedAt=DateTime.UtcNow 
        };

        _repo.Add(building);
        int rowsAffected = _repo.SaveChanges();
        return new IsSuccessAddResponse
        {
            Id = building.BuildingId,
            IsSuccess = true,
            Message = "تم إضافة المبنى بنجاح."
        };
    }

    public IsSuccessResponse ChangeActivityStatusById(long Id)
    {
        var building = _repo.Find(Id);
        if (building == null)
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "المبنى غير موجود أو ربما تم حذفه بالفعل."
            };

        bool isActive = building.IsActive;
        string newStatus = isActive ? "تعطيل" : "تنشيط";
        building.IsActive = !isActive;
        int rowsAffected = _repo.SaveChanges();
        return new IsSuccessResponse { IsSuccess = true, Message = $"تم {newStatus} المبنى بنجاح." };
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
                Message = "المبنى غير موجود أو ربما تم حذفه بالفعل."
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
                Message = "فشل الحذف.المبنى مرتبط بشقق أو سجلات بالفعل."
            };
        }
        return new IsSuccessResponse
        {
            IsSuccess = true,
            Message = "تم حذف المبنى بنجاح."
        };
    }

    public GetBuildingByIdResponse? GetBuildingById(long Id)
    {
        return _repo.GetBuildingById(Id);
    }

    public List<BuildingItemResponse> SearchBuildings(SearchBuildingsRequest request)
    {
        return _repo.SearchBuildings(request);
    }

    public List<LookupDTO> GetBuildingsLookUp()
    {
        return _repo.GetBuildingsLookUp();
    }

    public IsSuccessResponse Update(UpdateBuildingRequest request)
    {
        if (string.IsNullOrEmpty(request.Address) || string.IsNullOrEmpty(request.BuildingName))
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "يجب إدخال اسم المبنى و العنوان."
            };

        var building = _repo.GetWithApartments(request.BuildingId);
        if (building.Apartments.Any(a => a.FloorNumber > request.FloorsCount))
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "لا يمكن تقليل عدد الأدوار لهذا الحد لأنه يوجد شقق بأدوار أعلى."
            };

        building.Address = request.Address;
        building.IsActive = request.IsActive;
        building.BuildingName = request.BuildingName;
        building.ConstructionDate = request.ConstructionDate;
        building.ConstructionStatus = request.ConstructionStatus;
        building.Notes = request.Notes;
        building.CreatedBy = request.UserId;
        building.CreatedAt = DateTime.UtcNow;
        building.FloorsCount = request.FloorsCount;

        int rowsAffected = _repo.SaveChanges();
        return new IsSuccessResponse
        { 
            IsSuccess = true,
            Message = "تم تعديل المبنى بنجاح."
        };
    }

    public GetBuildingDetailsResponse? GetDetails(long Id)
    {
        return _repo.GetDetails(Id);
    }

    public byte? GetFloorsCount(long buildingId)
    {
        return _repo.GetFloorsCount(buildingId); 
    }
}
