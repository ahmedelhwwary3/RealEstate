

using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.PurchaseInvoices.DTOs;
using DataAccessLayer.Repositories.ReceiptAllocations.DTOs;
using DataAccessLayer.Repositories.Users;
using DataAccessLayer.Repositories.Users.Enums;
using RepositoryLayer.Repositories.PurchaseInvoiceItems;
using RepositoryLayer.Repositories.PurchaseInvoices;
using RepositoryLayer.Repositories.SupplierPaymentAllocations;
using RepositoryLayer.Repositories.SupplierPayments;

namespace BusinessLayer.PurchaseInvoice;

public class PurchaseInvoiceService : IPurchaseInvoiceService
{
    private readonly IPurchaseInvoiceRepository _repo;
    private readonly IUserRepository _userRepo;
    private readonly IPurchaseInvoiceItemRepository _purchaseInvoiceItemRepo;
    private readonly ISupplierPaymentAllocationRepository _supplierPaymentAllocationRepo;
    private readonly ISupplierPaymentRepository _supplierPaymentRepo;

    public PurchaseInvoiceService(
        IPurchaseInvoiceRepository repo,
        IUserRepository userRepo,
        IPurchaseInvoiceItemRepository purchaseInvoiceItemRepo,
        ISupplierPaymentAllocationRepository supplierPaymentAllocationRepo,
        ISupplierPaymentRepository supplierPaymentRepo)
    {
        _repo = repo;
        _userRepo = userRepo;
        _supplierPaymentAllocationRepo = supplierPaymentAllocationRepo;
        _supplierPaymentRepo = supplierPaymentRepo;
        _purchaseInvoiceItemRepo = purchaseInvoiceItemRepo;
    }

    public IsSuccessAddResponse Add(AddPurchaseInvoiceRequest request)
    {
        var sequence = _repo.GetNextSequence();
        if (sequence == null)
            return new AddReceiptAllocationResponse
            {
                IsSuccess = false,
                Message = "فشل إنشاء رقم فاتورة الشراء."
            };

        string receiptNumber = $"INV-{request.InvoiceDate.Year}-{sequence:D6}";
        var invoice = new DataAccessLayer.Entities.PurchaseInvoice
        {
            AdditionalCosts = request.AddtionalCosts,
            CreatedAt = DateTime.UtcNow,
            DiscountAmount = request.DiscountAmount,
            CreatedBy = request.UserId,
            InvoiceDate = request.InvoiceDate,
            PersonId = request.PersonId,
            Notes = request.Notes,
            SupplierInvoiceNumber = receiptNumber,
            PurchaseInvoiceItems = request.InvoiceItems.Select(i => new DataAccessLayer.Entities.PurchaseInvoiceItem
            {
                ItemId=i.ItemId,
                Quantity = i.Quantity,
                UnitCost = i.UnitCost??0,
                LineTotal = i.Quantity * i.UnitCost??0
            }).ToList()
        };

        _repo.Add(invoice);
        int affectedRows = _repo.SaveChanges();
        return new IsSuccessAddResponse
        {
            Id=invoice.PurchaseInvoiceId,
            IsSuccess=true,
            Message="تم إنشاء فاتورة الشراء بنجاح."
        };
    }

    public IsSuccessResponse DeleteWithPaymentsAndItems(long purchaseInvoiceId,long userId)
    {
        bool isAdmin = _userRepo.GetUserType(userId) == enUserType.Admin;
        if (!isAdmin)
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "فشل الحذف.المستخدم الحالي لا يملك صلاحية الحذف."
            };
        try
        {
            var invoice = _repo.GetWithPaymentsAndItems(purchaseInvoiceId);
            if (invoice == null)
                return new IsSuccessResponse
                {
                    IsSuccess = false,
                    Message = "فشل الحذف.الفاتورة غير موجودة."
                };

            _repo.ChangeAutoDetectChangesStatus(false);
            foreach (var item in invoice.PurchaseInvoiceItems)
            { 
                _purchaseInvoiceItemRepo.Delete(item);
            }

            foreach (var allocation in invoice.SupplierPaymentAllocations)
            {

                _supplierPaymentAllocationRepo.Delete(allocation);
                _supplierPaymentRepo.Delete(allocation.SupplierPayment);
            }
            _repo.Delete(invoice);
            _repo.ChangeAutoDetectChangesStatus(true);
            int affectedRows = _repo.SaveChanges();
            return new IsSuccessResponse
            {
                IsSuccess = true,
                Message = "تم حذف الفاتورة بنجاح."
            };
        }
        catch
        {
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "فشل الحذف لأن الفاتورة مرتبطة ببيانات أخرى في النظام."
            };
        }
    }

    public GetInvoiceDetailsResponse? GetInvoiceDetails(long invoiceId)
    {
        return _repo.GetInvoiceDetails(invoiceId); 
    }

    public GetPeriodResponse? GetPeriod(GetPurchaseInvoicesPeriodRequest request)
    {
        return _repo.GetPeriod(request);
    }

    public long? GetPersonId(long invoiceId)
    {
        return _repo.GetPersonId(invoiceId);
    }

    public decimal? GetRemainingAmount(long purchaseInvoiceId)
    {
        return _repo.GetRemainingAmount(purchaseInvoiceId);
    }

    public List<LookupDTO> GetUnpaidCompletedInvoicesLookUp(long personId)
    {
        return _repo.GetUnpaidCompletedInvoicesLookUp(personId);
    }
}
