
using DataAccessLayer.Repositories.RentalInstallments.DTOs;
using RepositoryLayer.Repositories.RentalInstallments;

namespace BusinessLayer.RentalInstallment;

public class RentalInstallmentService : IRentalInstallmentService
{
    private readonly IRentalInstallmentRepository _repo;

    public RentalInstallmentService(IRentalInstallmentRepository repo)
    {
        _repo = repo;
    }

    public List<RentalInstallmentInPeriodItemResponse> SearchInstallmentsInPeriod(SearchRentalInstallmentsInPeriodRequest request)
    {
        return _repo.SearchInstallmentsInPeriod(request);
    }
}
