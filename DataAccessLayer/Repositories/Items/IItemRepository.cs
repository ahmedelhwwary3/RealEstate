using DataAccessLayer;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.Items.DTOs;

namespace RepositoryLayer.Repositories.Items
{
    public interface IItemRepository : IRepository<DataAccessLayer.Entities.Item>
    {
        List<AvailableItemResponse> GetAvailableItems();
    }
}
