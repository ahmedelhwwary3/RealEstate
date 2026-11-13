using RepositoryLayer.Repositories.RentalDepositSettlements;

namespace BusinessLayer.RentalDepositSettlements;

public class RentalDepositSettlementService : IRentalDepositSettlementService
{
    private readonly IRentalDepositSettlementRepository _repo;

    public RentalDepositSettlementService(IRentalDepositSettlementRepository repo)
    {
        _repo = repo;
    }
}
