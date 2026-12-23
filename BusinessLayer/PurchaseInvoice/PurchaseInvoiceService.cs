

using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.PurchaseInvoices.DTOs;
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
        ////delete modified by
        //var invoice = new DataAccessLayer.Entities.PurchaseInvoice
        //{
        //    AdditionalCosts = request.AddtionalCosts,
        //    CreatedAt = DateTime.UtcNow,
        //    DiscountAmount = request.DiscountAmount,
        //    CreatedBy =,
        //    InvoiceDate = request.InvoiceDate,
        //    PersonId = request.PersonId,
        //    Notes = request.Notes,
        //    SupplierInvoiceNumber =,
        //    PurchaseInvoiceItems = request.Items.Select(i => new DataAccessLayer.Entities.PurchaseInvoiceItem
        //    {
        //        //DiscountAmount //delete
        //        Quantity = i.Quantity,
        //        UnitCost = i.UnitCost,
        //        LineTotal = i.Quantity * i.UnitCost
        //    }).ToList()
        //};
        return null;
    }

    public GetPeriodResponse? GetPeriod(GetPurchaseInvoicesPeriodRequest request)
    {
        return _repo.GetPeriod(request);
    }
}
