using DataAccessLayer;
using DataAccessLayer.Entities;

namespace RepositoryLayer.Repositories.InventoryMovements
{
    public class InventoryMovementRepository : Repository<InventoryMovement>, IInventoryMovementRepository
    {
        public InventoryMovementRepository(RealEstateDbContext context) : base(context)
        {
        }
    }
}
