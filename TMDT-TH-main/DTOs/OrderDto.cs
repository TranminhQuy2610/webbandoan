namespace webbandoan.DTOs
{
    public class OrderDto
    {
        public int UserID { get; set; }
        public List<OrderItemDto> Items { get; set; } = new List<OrderItemDto>();
    }

    public class OrderItemDto
    {
        public int FoodID { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
}
