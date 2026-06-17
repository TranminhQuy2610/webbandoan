namespace webbandoan.Patterns.Decorators
{
    /// <summary>
    /// HolidayDiscountDecorator - Concrete Decorator.
    /// Áp dụng giảm giá ngày lễ: giảm 20% trên giá từ decorator bên trong.
    /// </summary>
    public class HolidayDiscountDecorator : OrderPriceDecorator
    {
        private const decimal DiscountRate = 0.8m; // Giảm 20%

        public HolidayDiscountDecorator(IOrderPrice inner) : base(inner) { }

        public override decimal CalculateTotal()
        {
            decimal priceFromInner = _inner.CalculateTotal();
            return priceFromInner * DiscountRate;
        }
    }
}
