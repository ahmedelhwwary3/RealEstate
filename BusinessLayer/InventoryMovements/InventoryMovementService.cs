using RepositoryLayer.Repositories.InventoryMovements;

namespace BusinessLayer.InventoryMovements;

public class InventoryMovementService : IInventoryMovementService
{
    private readonly InventoryMovementRepository _repo;

    public InventoryMovementService(InventoryMovementRepository repo)
    {
        _repo = repo;
    }
}
