using RepositoryLayer.Repositories.ReceiptAllocations;

namespace BusinessLayer.ReceiptAllocations;

public class ReceiptAllocationService : IReceiptAllocationService
{
    private readonly IReceiptAllocationRepository _repo;

    public ReceiptAllocationService(IReceiptAllocationRepository repo)
    {
        _repo = repo;
    }
}
