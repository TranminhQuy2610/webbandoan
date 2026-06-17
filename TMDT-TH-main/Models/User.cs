namespace webbandoan.Models
{
    public class User
    {
        public int UserID { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string? Address { get; set; }
        public string? Phone { get; set; }
        
        public ICollection<Order>? Orders { get; set; }
    }
}
