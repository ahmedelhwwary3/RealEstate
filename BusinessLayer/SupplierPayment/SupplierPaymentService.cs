

using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.SupplierPaymentAllocation.DTOs;
using RepositoryLayer.Repositories.SupplierPayments;

namespace BusinessLayer.SupplierPayment;

public class SupplierPaymentService : ISupplierPaymentService
{
    private readonly ISupplierPaymentRepository _repo;

    public SupplierPaymentService(ISupplierPaymentRepository repo)
    {
        _repo = repo;
    }


    public IsSuccessAddResponse Add(AddSupplierPaymentRequest request)
    {
        if (request.Amount <= 0 || request.PersonId <= 0 ||
            request.PurchaseInvoiceId <= 0 || request.UserId <= 0)
            return new IsSuccessAddResponse
            {
                IsSuccess = false,
                Message = "فشل إنشاء الدفعة.بيانات الإدخال غير صحيحة."
            };
        var payment = new DataAccessLayer.Entities.SupplierPayment
        {
            CreatedAt = DateTime.UtcNow,
            //ModifiedAt
            CreatedBy = request.UserId,
            Notes = request.Notes,
            PaymentDate = request.PaymentDate,
            PersonId = request.PersonId
        };
        payment.SupplierPaymentAllocations.Add(new DataAccessLayer.Entities.SupplierPaymentAllocation
        {
            Amount = request.Amount,
            PurchaseInvoiceId = request.PurchaseInvoiceId
        });

        _repo.Add(payment);
        int affectedRows = _repo.SaveChanges();
        return new IsSuccessAddResponse
        {
            Id = payment.SupplierPaymentId,
            IsSuccess=true,
            Message= "تم إنشاء الدفعة بنجاح."
        };
    }

    public IsSuccessResponse Delete(long supplierPaymentId)
    {
        var payment = _repo.Find(supplierPaymentId); 

        if (payment == null)
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "الدفعة غير موجودة أو ربما تم حذفها بالفعل."
            };

        _repo.Delete(payment);
        try
        {
            int rowsAffected = _repo.SaveChanges();
        }
        catch
        {
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "فشل الحذف.الدفعة مرتبطة بسجلات بالفعل."
            };
        }
        return new IsSuccessResponse
        {
            IsSuccess = true,
            Message = "تم حذف الدفعة بنجاح."
        };
    }
}
