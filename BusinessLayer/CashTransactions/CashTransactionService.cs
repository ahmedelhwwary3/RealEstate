using RepositoryLayer.Repositories.CashTransactions;

namespace BusinessLayer.CashTransactions;

public class CashTransactionService : ICashTransactionService
{
    private readonly ICashTransactionRepository _repo;

    public CashTransactionService(ICashTransactionRepository repo)
    {
        _repo = repo;
    }
}
