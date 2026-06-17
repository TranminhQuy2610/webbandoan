using webbandoan.Models;

namespace webbandoan.Repositories
{
    public interface ISystemConfigRepository : IRepository<SystemConfig>
    {
        Task<string?> GetConfigValueAsync(string key);
    }
}
