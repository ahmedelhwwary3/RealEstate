using DataAccessLayer;
using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.People.DTOs;
using DataAccessLayer.Repositories.RentalContracts.DTOs;
using DataAccessLayer.Repositories.RentalInstallments.DTOs;

namespace RepositoryLayer.Repositories.RentalInstallments
{
    public interface IRentalInstallmentRepository : IRepository<RentalInstallment>
    {
        List<RentalInstallmentInPeriodItemResponse> SearchInstallmentsInPeriod(SearchRentalInstallmentsInPeriodRequest request);
        long? GetUnpaidInstallmentIdByApartmentId(long apartmentId);
        GetPeriodResponse? GetPeriod(GetRentalInstallmentPeriodRequest request);
        long? GetUnsettledDepositContractIdByApartmentId(long apartmentId);
    }
}
