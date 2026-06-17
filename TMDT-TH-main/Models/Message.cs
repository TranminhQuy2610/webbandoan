using System;

namespace webbandoan.Models
{
    public class Message
    {
        public int MessageId { get; set; }
        public int OrderId { get; set; } 
        public string SenderId { get; set; } = string.Empty;
        public string ReceiverId { get; set; } = string.Empty;
        public string MessageText { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsRead { get; set; } = false;
    }
}