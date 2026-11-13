using DataAccessLayer;
using DataAccessLayer.Entities;

namespace RepositoryLayer.Repositories.SystemSettings
{
    public class SystemSettingRepository : Repository<SystemSetting>, ISystemSettingRepository
    {
        public SystemSettingRepository(RealEstateDbContext context) : base(context)
        {
        }
    }
}
