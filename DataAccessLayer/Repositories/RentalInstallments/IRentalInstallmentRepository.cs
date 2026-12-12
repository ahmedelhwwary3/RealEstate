using DataAccessLayer;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.People.DTOs;
using DataAccessLayer.Repositories.RentalContracts.DTOs;
using DataAccessLayer.Repositories.RentalInstallments.DTOs;

namespace RepositoryLayer.Repositories.RentalInstallments
{
    public interface IRentalInstallmentRepository : IRepository<RentalInstallment>
    {
        Task<List<RentalInstallmentInPeriodItemResponse>> SearchInstallmentsInPeriodAsync(SearchRentalInstallmentsInPeriodRequest request);
        Task<long?> GetUnpaidInstallmentIdByApartmentIdAsync(long apartmentId);
    }
}
