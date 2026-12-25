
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

    public List<AvailableItemResponse> SearchAvailableItems(SearchAvailableItemsRequest request)
    {
        return _repo.GetAvailableItems(request);
    }

    public List<ItemResponse> SearchItems(SearchItemsRequest request)
    {
        return _repo.SearchItems(request);
    }
}
