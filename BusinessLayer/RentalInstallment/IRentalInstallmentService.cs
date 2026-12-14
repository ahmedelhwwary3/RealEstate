using DataAccessLayer.Repositories.RentalInstallments.DTOs;

namespace BusinessLayer.RentalInstallment;

public interface IRentalInstallmentService
{
    List<RentalInstallmentInPeriodItemResponse> SearchInstallmentsInPeriod(SearchRentalInstallmentsInPeriodRequest request);
}
