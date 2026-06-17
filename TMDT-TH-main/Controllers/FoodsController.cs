using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using webbandoan.Models;
using webbandoan.Patterns; 
using webbandoan.Repositories;

namespace webbandoan.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FoodsController : ControllerBase
    {
        private readonly IFoodRepository _foodRepository;

        public FoodsController(IFoodRepository foodRepository)
        {
            _foodRepository = foodRepository;
        }

        // 1. Lấy danh sách tất cả món ăn
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Food>>> GetFoods()
        {
            // Ghi Log khi có người truy cập menu
            LoggerSingleton.Instance.Log("Truy vấn: Lấy toàn bộ danh sách món ăn.");

            var result = await _foodRepository.GetAllAsync();
            return Ok(result);
        }

        // 2. Lấy chi tiết 1 món ăn theo ID
        [HttpGet("{id}")]
        public async Task<ActionResult<Food>> GetFood(int id)
        {
            var food = await _foodRepository.GetByIdAsync(id);

            if (food == null)
            {
                LoggerSingleton.Instance.Log($"LỖI: Không tìm thấy món ăn có ID = {id}");
                return NotFound(new { message = "Món ăn không tồn tại!" });
            }

            LoggerSingleton.Instance.Log($"Truy vấn: Xem chi tiết món '{food.FoodName}' (ID: {id})");
            return food;
        }

        // 3. Thêm món ăn mới (Chỉ dành cho Admin)
        [HttpPost]
        public async Task<ActionResult<Food>> PostFood(Food food)
        {
            await _foodRepository.AddAsync(food);
            await _foodRepository.SaveChangesAsync();

            LoggerSingleton.Instance.Log($"HỆ THỐNG: Đã thêm món mới '{food.FoodName}' thành công.");

            return CreatedAtAction("GetFood", new { id = food.FoodId }, food);
        }

        // 4. Cập nhật thông tin món ăn
        [HttpPut("{id}")]
        public async Task<IActionResult> PutFood(int id, Food food)
        {
            if (id != food.FoodId)
            {
                LoggerSingleton.Instance.Log("LỖI: Cập nhật thất bại do ID không khớp.");
                return BadRequest("ID món ăn không khớp!");
            }

            _foodRepository.Update(food);

            try
            {
                await _foodRepository.SaveChangesAsync();
                LoggerSingleton.Instance.Log($"HỆ THỐNG: Đã cập nhật thông tin cho món '{food.FoodName}'.");
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _foodRepository.ExistsAsync(id))
                {
                    return NotFound("Món ăn không còn tồn tại trong hệ thống!");
                }
                throw;
            }

            return Ok(new { message = "Cập nhật thành công!" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFood(int id)
        {
            var food = await _foodRepository.GetByIdAsync(id);
            if (food == null)
            {
                return NotFound();
            }

            _foodRepository.Delete(food);
            await _foodRepository.SaveChangesAsync();

            LoggerSingleton.Instance.Log($"CẢNH BÁO: Món ăn '{food.FoodName}' đã bị xóa khỏi hệ thống.");

            return Ok(new { message = $"Đã xóa món {food.FoodName}" });
        }
        // =============================================================
        // GET /api/Foods/variants/{foodId}
        // Endpoint xử lý nạp danh sách biến thể thật từ DB lên trang chi tiết món ăn
        // =============================================================
        [HttpGet("variants/{foodId}")]
        public async Task<ActionResult<IEnumerable<FoodVariant>>> GetFoodVariants(int foodId)
        {
            try
            {
                // Gọi qua tầng Repository trung gian truy vấn dữ liệu từ SQL Server
                var variants = await _foodRepository.GetVariantsByFoodIdAsync(foodId);
                
                // Ghi log Singleton theo dõi hệ thống
                LoggerSingleton.Instance.Log($"Truy vấn: Tải {variants.Count} biến thể cấu hình cho món ăn ID {foodId}.");
                
                return Ok(variants);
            }
            catch (Exception ex)
            {
                LoggerSingleton.Instance.Log($"LỖI: Không thể tải biến thể cho món ăn ID {foodId}. Chi tiết: {ex.Message}");
                return StatusCode(500, new { message = "Lỗi hệ thống nạp dữ liệu biến thể!" });
            }
        }
    }
}