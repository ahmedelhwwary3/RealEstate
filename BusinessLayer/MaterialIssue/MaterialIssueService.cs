

using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.MaterialIssueItem.DTOs;
using DataAccessLayer.Repositories.MaterialIssues;
using DataAccessLayer.Repositories.ReceiptAllocations.DTOs;
using RepositoryLayer.Repositories.PurchaseInvoiceItems;

namespace BusinessLayer.MaterialIssue;

public class MaterialIssueService : IMaterialIssueService
{
    private readonly IMaterialIssueRepository _repo;
    private IPurchaseInvoiceItemRepository _purchaseItemRepo;

    public MaterialIssueService(
        IMaterialIssueRepository repo,
        IPurchaseInvoiceItemRepository purchaseItemRepo)
    {
        _repo = repo;
        _purchaseItemRepo = purchaseItemRepo;
    }

    public IsSuccessAddResponse Add(AddMaterialsIssueRequest request)
    {   
        var issue = new DataAccessLayer.Entities.MaterialIssue
        { 
            //modifed
            CreatedAt = DateTime.UtcNow, 
            ApartmentId=request.ApartmentId,
            BuildingId=request.BuildingId,
            IssueDate=request.IssueDate, 
            CreatedBy = request.UserId, 
            Notes = request.Notes, 
            MaterialIssueItems = request.Materials.Select(i => new DataAccessLayer.Entities.MaterialIssueItem
            {
                ItemId = i.PurchaseItemId.HasValue ? 
                _purchaseItemRepo.GetItemId(i.PurchaseItemId.Value).Value : i.ItemId,
                Quantity = i.Quantity,
                UnitCost = i.UnitCost 
            }).ToList()
        };

        _repo.Add(issue);
        int affectedRows = _repo.SaveChanges();
        return new IsSuccessAddResponse
        {
            Id = issue.MaterialIssueId,
            IsSuccess = true,
            Message = "تم تسجيل الصرف بنجاح."
        };
    }
}
