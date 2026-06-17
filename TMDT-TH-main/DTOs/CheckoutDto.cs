using System.Collections.Generic;
using System.Text.Json.Serialization; // 1. BẮT BUỘC PHẢI THÊM DÒNG NÀY

namespace webbandoan.DTOs
{
    public class CheckoutRequestDto
    {
        public int UserId { get; set; }
        public List<CartItemDto> Items { get; set; } = new List<CartItemDto>();
        public string PaymentMethod { get; set; } = string.Empty;
        public List<string>? DiscountTypes { get; set; }
        public string ReceiverName { get; set; } = string.Empty;
        public string ReceiverPhone { get; set; } = string.Empty;
        public string ReceiverAddress { get; set; } = string.Empty;
        public string? Note { get; set; }
    }

    public class CartItemDto
    {
        public int FoodId { get; set; }
        public int Quantity { get; set; }
        public List<int>? SelectedVariantIds { get; set; } 

        [JsonPropertyName("price")] // 2. THÊM DÒNG NÀY ĐỂ ĐỒNG BỘ CHỮ VIẾT THƯỜNG TỪ JAVASCRIPT
        public decimal Price { get; set; }
    }
}