using Microsoft.EntityFrameworkCore;
using webbandoan.Models;

namespace webbandoan.Repositories
{
    /// <summary>
    /// FoodRepository - Triển khai các hàm truy vấn đặc thù cho món ăn.
    /// </summary>
    public class FoodRepository : Repository<Food>, IFoodRepository
    {
        public FoodRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<Food>> GetFoodsByCategoryAsync(int categoryId)
        {
            return await _dbSet
                .Where(f => f.CategoryId == categoryId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Food>> GetFoodsWithReviewsAsync()
        {
            return await _dbSet
                .Include(f => f.Reviews)
                .ToListAsync();
        }
        public async Task<List<FoodVariant>> GetVariantsByIdsAsync(List<int> variantIds)
        {
            if (variantIds == null || !variantIds.Any()) 
                return new List<FoodVariant>();

            return await _context.FoodVariants
                                 .Where(v => variantIds.Contains(v.VariantID))
                                 .ToListAsync();
        }
        public async Task<List<FoodVariant>> GetVariantsByFoodIdAsync(int foodId)
        {
            return await _context.FoodVariants
                                 .Where(v => v.FoodID == foodId)
                                 .ToListAsync();
        }
    }
}
