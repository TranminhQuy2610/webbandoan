using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using webbandoan.Models;

namespace webbandoan.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MessagesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MessagesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Messages/order/{orderId}
        [HttpGet("order/{orderId}")]
        public async Task<IActionResult> GetOrderMessages(int orderId)
        {
            try
            {
                var messages = await _context.Messages
                    .Where(m => m.OrderId == orderId) // Đảm bảo đã có OrderId trong class Message
                    .OrderBy(m => m.CreatedAt)
                    .Select(m => new
                    {
                        Sender = m.SenderId,    // Map SenderId sang Sender
                        Content = m.MessageText, // Map MessageText sang Content
                        m.CreatedAt
                    })
                    .ToListAsync();

                return Ok(messages);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi server: " + ex.Message });
            }
        }

        // POST: api/Messages/send
        [HttpPost("send")]
        public async Task<IActionResult> SendMessage([FromBody] MessageDto dto)
        {
            if (dto.OrderId <= 0 || string.IsNullOrEmpty(dto.MessageText))
                return BadRequest(new { message = "Dữ liệu không hợp lệ" });

            try
            {
                var msg = new Message
                {
                    OrderId = dto.OrderId,
                    SenderId = dto.SenderId,    // Gán dữ liệu cũ vào trường tên mới
                    MessageText = dto.MessageText, // Gán dữ liệu cũ vào trường tên mới
                    CreatedAt = DateTime.Now
                };

                _context.Messages.Add(msg);
                await _context.SaveChangesAsync();

                return Ok(new { success = true });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Không thể lưu tin nhắn: " + ex.Message });
            }
        }
    }

    public class MessageDto
    {
        public int OrderId { get; set; }
        public string SenderId { get; set; } = "";      // ✅ Match frontend
        public string ReceiverId { get; set; } = "";    // ✅ Thêm ReceiverId
        public string MessageText { get; set; } = "";   
    }

}