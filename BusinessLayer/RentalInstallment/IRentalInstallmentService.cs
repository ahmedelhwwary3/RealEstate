using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.RentalInstallments.DTOs;
using DataAccessLayer.Repositories.SaleInstallments.DTOs;

namespace BusinessLayer.RentalInstallment;

public interface IRentalInstallmentService
{
    List<RentalInstallmentInPeriodItemResponse> SearchInstallmentsInPeriod(SearchRentalInstallmentsInPeriodRequest request);
    GetPeriodResponse GetPeriod(GetRentalInstallmentPeriodRequest request);
}
