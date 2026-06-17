namespace webbandoan.Patterns.Decorators
{
    /// <summary>
    /// StudentDiscountDecorator - Concrete Decorator.
    /// Áp dụng giảm giá sinh viên: giảm 10% trên giá từ decorator bên trong.
    /// </summary>
    public class StudentDiscountDecorator : OrderPriceDecorator
    {
        private const decimal DiscountRate = 0.9m; // Giảm 10%

        public StudentDiscountDecorator(IOrderPrice inner) : base(inner) { }

        public override decimal CalculateTotal()
        {
            decimal priceFromInner = _inner.CalculateTotal();
            return priceFromInner * DiscountRate;
        }
    }
}
