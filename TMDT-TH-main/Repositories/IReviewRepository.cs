using webbandoan.Models;

namespace webbandoan.Repositories
{
    /// <summary>
    /// Interface riêng cho Review - Kế thừa IRepository và thêm các hàm truy vấn đặc thù cho đánh giá.
    /// </summary>
    public interface IReviewRepository : IRepository<Review>
    {
        Task<IEnumerable<Review>> GetReviewsByFoodIdAsync(int foodId);
        Task<IEnumerable<Review>> GetReviewsByUserIdAsync(int userId);
    }
}
