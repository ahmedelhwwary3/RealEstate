
using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Enums;
using DataAccessLayer.Repositories.Buildings.DTOs;
using DataAccessLayer.Repositories.Reports.DTOs;
using RepositoryLayer.Repositories.Buildings; 

namespace BusinessLayer.Building;

public class BuildingService : IBuildingService
{
    private readonly IBuildingRepository _repo;

    public BuildingService(IBuildingRepository repo)
    {
        _repo = repo;
    }

    public async Task<IsSuccessAddResponse> AddAsync(AddBuildingRequest request)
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
            IsActive = request.IsActive,
            BuildingName = request.BuildingName,
            ConstructionDate = request.ConstructionDate,
            ConstructionStatus = request.ConstructionStatus,
            Notes = request.Notes,
            CreatedBy = request.UserId,
            CreatedAt=DateTime.UtcNow 
        };

        await _repo.AddAsync(building);
        int rowsAffected = await _repo.SaveChangesAsync();
        return new IsSuccessAddResponse
        {
            Id = building.BuildingId,
            IsSuccess = true,
            Message = "تم إضافة المبنى بنجاح."
        };
    }

    public async Task<IsSuccessResponse> ChangeActivityStatusByIdAsync(long Id)
    {
        var building = await _repo.FindAsync(Id);
        if (building == null)
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "المبنى غير موجود أو ربما تم حذفه بالفعل."
            };

        bool isActive = building.IsActive;
        string newStatus = isActive ? "تعطيل" : "تنشيط";
        building.IsActive = !isActive;
        int rowsAffected = await _repo.SaveChangesAsync();
        return new IsSuccessResponse { IsSuccess = true, Message = $"تم {newStatus} المبنى بنجاح." };
    }

    public async Task<IsSuccessResponse> DeleteByIdAsync(long Id)
    {
        var building = await _repo.FindAsync(Id);
          
        if (building == null)
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "المبنى غير موجود أو ربما تم حذفه بالفعل."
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
                Message = "فشل الحذف.المبنى مرتبط بسجلات بالفعل."
            };
        }
        return new IsSuccessResponse
        {
            IsSuccess = true,
            Message = "تم حذف المبنى بنجاح."
        };
    }

    public async Task<GetBuildingByIdResponse?> GetBuildingByIdAsync(long Id)
    {
        return await _repo.GetBuildingByIdAsync(Id);
    }

    public async Task<List<BuildingItemResponse>> SearchBuildingsAsync(SearchBuildingsRequest request)
    {
        return await _repo.SearchBuildingsAsync(request);
    }

    public async Task<List<LookupDTO>> GetBuildingsLookUpAsync()
    {
        return await _repo.GetBuildingsLookUpAsync();
    }

    public async Task<IsSuccessResponse> UpdateAsync(UpdateBuildingRequest request)
    {
        if (string.IsNullOrEmpty(request.Address) || string.IsNullOrEmpty(request.BuildingName))
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "يجب إدخال اسم المبنى و العنوان."
            };

        var building = await _repo.FindAsync(request.BuildingId);
        building.Address = request.Address;
        building.IsActive = request.IsActive;
        building.BuildingName = request.BuildingName;
        building.ConstructionDate = request.ConstructionDate;
        building.ConstructionStatus = request.ConstructionStatus;
        building.Notes = request.Notes;
        building.CreatedBy = request.UserId;
        building.CreatedAt = DateTime.UtcNow;

        int rowsAffected = await _repo.SaveChangesAsync();
        return new IsSuccessResponse
        { 
            IsSuccess = true,
            Message = "تم تعديل المبنى بنجاح."
        };
    }

    public async Task<GetBuildingDetailsResponse?> GetDetailsAsync(long Id)
    {
        return await _repo.GetDetailsAsync(Id);
    }
}
