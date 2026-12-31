
using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.Items.DTOs;
using DataAccessLayer.Repositories.Users;
using DataAccessLayer.Repositories.Users.Enums;
using RepositoryLayer.Repositories.Items;

namespace BusinessLayer.Item;

public class ItemService : IItemService
{
    private readonly IItemRepository _repo;
    private readonly IUserRepository _userRepo;

    public ItemService(
        IItemRepository repo,
        IUserRepository userRepo)
    {
        _repo = repo;
        _userRepo = userRepo;
    }

    public IsSuccessResponse ChangeActivityStatus(long itemId)
    {
        var item = _repo.Find(itemId);
        if (item == null)
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "الصنف غير موجود."
            };

        string message = !item.IsActive ? "تنشيط" : "تعطيل";
        item.IsActive = !item.IsActive;
        int rowsAffected = _repo.SaveChanges();
        return new IsSuccessResponse
        {
            IsSuccess = true,
            Message = $"تم {message} الصنف بنجاح."
        };
    }

    public IsSuccessResponse Delete(long itemId,long userId)
    {
        enUserType userType = _userRepo.GetUserType(userId);
        if (userType != enUserType.Admin)
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "فشل حذف الصنف.المستخدم لا يملك صلاحية الحذف."
            };

        var item = _repo.Find(itemId);
        if (item == null)
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "الصنف غير موجود."
            };

        try
        {
            _repo.Delete(item);
           int rowsAffected= _repo.SaveChanges();
        }
        catch
        {
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "فشل حذف الصنف.الصنف مرتبط بسجلات أخرى في النظام."
            };
        }

        return new IsSuccessResponse
        {
            IsSuccess = true,
            Message = "تم حذف الصنف بنجاح."
        };
    }

    public IsSuccessResponse IsUniqueName(string name, long? itemId = null)
    {
        if (itemId.HasValue)
        {
            var item = _repo.Find(itemId.Value);
            if (item == null)
                return new IsSuccessResponse
                {
                    IsSuccess=false,
                    Message="الصنف غير موجود."
                };

            if(item.ItemName==name)
                return new IsSuccessResponse
                {
                    IsSuccess = true 
                }; 
        }

        bool exists = _repo.ExistsByName(name);
        return !exists?new IsSuccessResponse { IsSuccess=true}:
           new IsSuccessResponse
           {
               IsSuccess=false,
               Message="هذا الاسم موجود بالفعل."
           };
    }

    public GetItemResonse? GetItemById(long itemId)
    {
        return _repo.GetItemById(itemId); 
    }

    public List<AvailableForPurchaseItemResponse> SearchAvailableForPurchaseItems(SearchAvailableItemsRequest request)
    {
        return _repo.SearchAvailableForPurchaseItems(request);
    }

    public List<ItemResponse> SearchItems(SearchItemsRequest request)
    {
        return _repo.SearchItems(request);
    }

    public IsSuccessAddResponse Add(AddItemRequest request)
    {
        var uniqueResult = IsUniqueName(request.ItemName);
        if (!uniqueResult.IsSuccess)
            return new IsSuccessAddResponse
            {
                IsSuccess = false,
                Message = "هذا الاسم موجود بالفعل."
            };

        var item = new DataAccessLayer.Entities.Item
        {
            CreatedAt = DateTime.UtcNow,
            IsActive = request.IsActive,
            Category = request.Category,
            CreatedBy = request.UserId,
            ItemName = request.ItemName,
            Notes = request.Notes,
            Unit = request.Unit
        };

        _repo.Add(item);
        int affectedRows = _repo.SaveChanges();
        return new IsSuccessAddResponse
        {
            Id = item.ItemId,
            IsSuccess = true,
            Message = "تم إضافة الصنف بنجاح."
        };
    }

    public IsSuccessResponse Update(UpdateItemRequest request)
    {
        var uniqueResult = IsUniqueName(request.ItemName,request.ItemId);
        if (!uniqueResult.IsSuccess)
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "هذا الاسم موجود بالفعل."
            };

        var item = _repo.Find(request.ItemId);
        item.ModifiedAt = DateTime.UtcNow;
        item.IsActive = request.IsActive;
        item.Category = request.Category;
        item.ModifiedBy = request.UserId;
        item.ItemName = request.ItemName;
        item.Notes = request.Notes;
        item.Unit = request.Unit; 

        int affectedRows = _repo.SaveChanges();
        return new IsSuccessResponse
        { 
            IsSuccess = true,
            Message = "تم تعديل الصنف بنجاح."
        };
    }

    public List<AvailableForIssueItemResponse> SearchAvailableForIssueItems(SearchAvailableItemsRequest request)
    {
        return _repo.SearchAvailableForIssueItems(request); 
    }

    public GetItemDetailsResponse? GetItemDetails(long itemId)
    {
        return _repo.GetItemDetails(itemId);
    }
}
