using webbandoan.Models;

namespace webbandoan.Repositories
{
    /// <summary>
    /// Interface riêng cho Order - Kế thừa IRepository và thêm các hàm truy vấn đặc thù cho đơn hàng.
    /// </summary>
    public interface IOrderRepository : IRepository<Order>
    {
        Task<IEnumerable<Order>> GetOrdersByUserIdAsync(int userId);
        Task<IEnumerable<Order>> GetAllOrdersWithDetailsAsync();
        Task<IEnumerable<Order>> GetPendingOrdersAsync();
        Task<Order?> GetOrderWithItemsAsync(int orderId);
    }
}
