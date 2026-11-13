using DataAccessLayer;
using DataAccessLayer.Entities;

namespace RepositoryLayer.Repositories.ActivityLogs
{
    public class ActivityLogRepository : Repository<ActivityLog>, IActivityLogRepository
    {
        public ActivityLogRepository(RealEstateDbContext context) : base(context)
        {
        }
    }
}
