using Microsoft.EntityFrameworkCore;
using webbandoan.Models;

namespace webbandoan.Repositories
{
    public class ShipperRepository : Repository<Shipper>, IShipperRepository
    {
        public ShipperRepository(AppDbContext context) : base(context) { }

        public async Task<Shipper?> LoginAsync(string phone, string password)
        {
            return await _dbSet.FirstOrDefaultAsync(s => s.Phone == phone && s.Password == password && s.IsActive);
        }
    }
}
