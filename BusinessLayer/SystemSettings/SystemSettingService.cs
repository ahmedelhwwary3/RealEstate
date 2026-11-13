using RepositoryLayer.Repositories.SystemSettings;

namespace BusinessLayer.SystemSettings;

public class SystemSettingService : ISystemSettingService
{
    private readonly ISystemSettingRepository _repo;

    public SystemSettingService(ISystemSettingRepository repo)
    {
        _repo = repo;
    }
}
