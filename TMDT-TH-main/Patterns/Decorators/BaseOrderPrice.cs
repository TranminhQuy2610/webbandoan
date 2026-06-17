namespace webbandoan.Patterns.Decorators
{
    /// <summary>
    /// BaseOrderPrice - Concrete Component.
    /// Lưu giữ subtotal gốc (chưa áp dụng giảm giá nào) và trả về đúng giá trị đó.
    /// </summary>
    public class BaseOrderPrice : IOrderPrice
    {
        private readonly decimal _subtotal;

        public BaseOrderPrice(decimal subtotal)
        {
            _subtotal = subtotal;
        }

        public decimal CalculateTotal() => _subtotal;
    }
}
