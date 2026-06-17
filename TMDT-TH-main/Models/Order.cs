namespace webbandoan.Models
{
    public class Order
    {
        public int OrderID { get; set; }
        public int UserID { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "Pending"; // Mặc định là đang chờ xử lý

       
        public string? ReceiverName { get; set; }
        public string? ReceiverPhone { get; set; }
        public string? ReceiverAddress { get; set; }
        public User? User { get; set; }

        // New fields strictly matching SQL exactly
        public int? ShipperID { get; set; }
        public string? PaymentMethod { get; set; } = "Cash";
        public bool IsPaid { get; set; } = false;
        public string? Note { get; set; }
        public DateTime? CompletedDate { get; set; }
        public Shipper? Shipper { get; set; }

        // Một đơn hàng có nhiều món ăn chi tiết
        public ICollection<OrderItem>? OrderItems { get; set; }
    }
}
