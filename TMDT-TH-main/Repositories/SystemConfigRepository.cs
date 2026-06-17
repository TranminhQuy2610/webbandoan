using Microsoft.EntityFrameworkCore;
using webbandoan.Models;

namespace webbandoan.Repositories
{
    public class SystemConfigRepository : Repository<SystemConfig>, ISystemConfigRepository
    {
        public SystemConfigRepository(AppDbContext context) : base(context) { }

        public async Task<string?> GetConfigValueAsync(string key)
        {
            var config = await _dbSet.FirstOrDefaultAsync(c => c.ConfigKey == key);
            return config?.ConfigValue;
        }
    }
}
