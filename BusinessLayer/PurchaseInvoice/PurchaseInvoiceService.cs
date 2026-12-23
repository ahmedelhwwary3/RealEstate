

using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.PurchaseInvoices.DTOs;
using DataAccessLayer.Repositories.ReceiptAllocations.DTOs;
using RepositoryLayer.Repositories.PurchaseInvoices;

namespace BusinessLayer.PurchaseInvoice;

public class PurchaseInvoiceService : IPurchaseInvoiceService
{
    private readonly IPurchaseInvoiceRepository _repo;

    public PurchaseInvoiceService(IPurchaseInvoiceRepository repo)
    {
        _repo = repo;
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
                UnitCost = i.UnitCost,
                LineTotal = i.Quantity * i.UnitCost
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

    public GetPeriodResponse? GetPeriod(GetPurchaseInvoicesPeriodRequest request)
    {
        return _repo.GetPeriod(request);
    }
}
