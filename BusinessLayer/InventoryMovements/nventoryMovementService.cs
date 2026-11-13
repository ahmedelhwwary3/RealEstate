using RepositoryLayer.Repositories.InventoryMovements;

namespace BusinessLayer.InventoryMovements;

public class nventoryMovementService : InventoryMovementService
{
    private readonly InventoryMovementRepository _repo;

    public nventoryMovementService(InventoryMovementRepository repo)
    {
        _repo = repo;
    }
}
