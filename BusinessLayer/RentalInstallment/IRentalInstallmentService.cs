using DataAccessLayer.Repositories.RentalInstallments.DTOs;

namespace BusinessLayer.RentalInstallment;

public interface IRentalInstallmentService
{
    Task<List<RentalInstallmentInPeriodItemResponse>> SearchInstallmentsInPeriodAsync(SearchRentalInstallmentsInPeriodRequest request);
}
