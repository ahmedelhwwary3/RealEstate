using DataAccessLayer;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.RentalContracts.DTOs;
using DataAccessLayer.Repositories.RentalContracts.Enums;

namespace RepositoryLayer.Repositories.RentalContracts
{
    public interface IRentalContractRepository : IRepository<RentalContract>
    {
        List<RentalContractItemResponse> SearchRentalContracts(SearchRentalInstallmentsRequest request);
        GetRentalContractByIdResponse? GetContractById(long rentalContractId);
        GetRentalContractActionDataResponse? GetContractActionDataById(long rentalContractId);
        RentalContract? GetWithRecieptAndInstallments(long rentalContractId);
        enRentalContractStatus? GetContractStatus(long rentalContractId);
        GetRentalContractWithInstallmentsResponse? GetContractWithInstallments(long rentalContractId);
        GetDepositsSummaryResponse? GetDepositsSummary();
        long? GetUnpaidDepositContractIdByApartmentId(long apartmentId);
        bool HasDueAmount(long rentalContractId);
        bool HasDepositAnyPayment(long rentalContractId);
        decimal GetDepositPaidAmount(long rentalContractId);
    }
}
