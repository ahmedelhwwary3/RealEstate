using RepositoryLayer.Repositories.CustomerRefunds;

namespace BusinessLayer.CustomerRefunds;

public class CustomerRefundService : ICustomerRefundService
{
    private readonly ICustomerRefundRepository _repo;

    public CustomerRefundService(ICustomerRefundRepository repo)
    {
        _repo = repo;
    }
}
