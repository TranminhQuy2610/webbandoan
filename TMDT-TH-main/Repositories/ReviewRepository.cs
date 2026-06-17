using Microsoft.EntityFrameworkCore;
using webbandoan.Models;

namespace webbandoan.Repositories
{
    /// <summary>
    /// ReviewRepository - Triển khai các hàm truy vấn đặc thù cho đánh giá.
    /// </summary>
    public class ReviewRepository : Repository<Review>, IReviewRepository
    {
        public ReviewRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<Review>> GetReviewsByFoodIdAsync(int foodId)
        {
            return await _dbSet
                .Where(r => r.FoodID == foodId)
                .Include(r => r.User)
                .OrderByDescending(r => r.ReviewDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Review>> GetReviewsByUserIdAsync(int userId)
        {
            return await _dbSet
                .Where(r => r.UserID == userId)
                .OrderByDescending(r => r.ReviewDate)
                .ToListAsync();
        }
    }
}
