using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using webbandoan.Models; // Đảm bảo đúng namespace chứa AppDbContext của bạn

namespace webbandoan.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CategoriesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Categories
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Category>>> GetCategories()
        {
            // Lấy toàn bộ danh mục từ database trả về cho giao diện admin
            return await _context.Categories.ToListAsync();
        }
    }
}