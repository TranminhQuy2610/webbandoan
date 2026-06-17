using Microsoft.AspNetCore.SignalR;
using webbandoan.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;
using System.Linq;

namespace webbandoan.Hubs
{
    public class ChatHub : Hub
    {
        private readonly AppDbContext _context;

        public ChatHub(AppDbContext context)
        {
            _context = context;
        }

        // 1. Hàm gửi tin nhắn
        public async Task SendMessage(string sender, string receiver, string message)
        {
            if (string.IsNullOrWhiteSpace(message)) return;

            var msg = new Message
            {
                SenderId = sender,
                ReceiverId = receiver,
                MessageText = message,
                CreatedAt = DateTime.Now,
                IsRead = false
            };

            // Đảm bảo là _context.Messages (có chữ s)
            _context.Messages.Add(msg);
            await _context.SaveChangesAsync();

            await Clients.All.SendAsync("ReceiveMessage", sender, receiver, message);
        }

        // 2. Hàm lấy lịch sử chat
        public async Task LoadChatHistory(string userKey)
        {
            // Đảm bảo là _context.Messages (có chữ s)
            var history = await _context.Messages
                .Where(m => (m.SenderId == userKey && m.ReceiverId == "Admin")
                         || (m.SenderId == "Admin" && m.ReceiverId == userKey))
                .OrderBy(m => m.CreatedAt)
                .Select(m => new {
                    sender = m.SenderId == userKey ? "user" : "admin",
                    text = m.MessageText,
                    time = m.CreatedAt.ToString("HH:mm:ss")
                })
                .ToListAsync();

            await Clients.Caller.SendAsync("ReceiveChatHistory", history);
        }
    }
}