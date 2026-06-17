using Microsoft.AspNetCore.Mvc;
using webbandoan.Models;
using Microsoft.EntityFrameworkCore;
using webbandoan.Repositories;

namespace webbandoan.Controllers
{
   
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewsController : ControllerBase
    {
        private readonly IReviewRepository _reviewRepository;

        public ReviewsController(IReviewRepository reviewRepository)
        {
            _reviewRepository = reviewRepository;
        }

        
        [HttpGet("food/{foodId}")]
        public async Task<ActionResult<IEnumerable<object>>> GetReviews(int foodId)
        {
            var foodReviews = await _reviewRepository.GetReviewsByFoodIdAsync(foodId);
            var result = foodReviews.Select(r => new {
                    r.ReviewID,
                    username = r.User?.Username,
                    r.Content,
                    r.Rating,
                    r.ReviewDate
                }).ToList();
            return Ok(result);
        }

        // API: Gửi bình luận mới
        [HttpPost]
        public async Task<IActionResult> PostReview(Review review)
        {
            await _reviewRepository.AddAsync(review);
            await _reviewRepository.SaveChangesAsync();
            return Ok(new { message = "Gửi bình luận thành công!" });
        }
    }
    
}
