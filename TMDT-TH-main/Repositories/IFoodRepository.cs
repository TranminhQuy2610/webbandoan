using webbandoan.Models;

namespace webbandoan.Repositories
{
    /// <summary>
    /// Interface riêng cho Food - Kế thừa IRepository và thêm các hàm truy vấn đặc thù cho món ăn.
    /// </summary>
    public interface IFoodRepository : IRepository<Food>
    {
        Task<IEnumerable<Food>> GetFoodsByCategoryAsync(int categoryId);
        Task<IEnumerable<Food>> GetFoodsWithReviewsAsync();
        Task<List<FoodVariant>> GetVariantsByIdsAsync(List<int> variantIds);
        Task<List<FoodVariant>> GetVariantsByFoodIdAsync(int foodId);
    }
}
