using Microsoft.EntityFrameworkCore;
using webbandoan.Models;

namespace webbandoan.Repositories
{
    /// <summary>
    /// OrderRepository - Triển khai các hàm truy vấn đặc thù cho đơn hàng.
    /// </summary>
    public class OrderRepository : Repository<Order>, IOrderRepository
    {
        public OrderRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<Order>> GetOrdersByUserIdAsync(int userId)
        {
            return await _dbSet
                .Where(o => o.UserID == userId)
                .Include(o => o.OrderItems!)
                    .ThenInclude(oi => oi.Food)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Order>> GetAllOrdersWithDetailsAsync()
        {
            return await _dbSet
                .Include(o => o.OrderItems!)
                    .ThenInclude(oi => oi.Food)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Order>> GetPendingOrdersAsync()
        {
            return await _dbSet
                .Where(o => o.Status == "Pending")
                .OrderByDescending(o => o.OrderID)
                .ToListAsync();
        }

        public async Task<Order?> GetOrderWithItemsAsync(int orderId)
        {
            return await _dbSet
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.OrderID == orderId);
        }
    }
}
