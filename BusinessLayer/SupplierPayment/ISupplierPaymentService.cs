using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.SupplierPaymentAllocation.DTOs;

namespace BusinessLayer.SupplierPayment;

public interface ISupplierPaymentService
{
    IsSuccessAddResponse Add(AddSupplierPaymentRequest request);
    IsSuccessResponse Delete(long supplierPaymentId );
}
