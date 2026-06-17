namespace webbandoan.Patterns.Decorators
{
    /// <summary>
    /// OrderPriceDecorator - Abstract Decorator Base.
    /// Bọc một IOrderPrice từ bên ngoài và ủy quyền (delegate) lời gọi CalculateTotal()
    /// cho đối tượng được bọc, giúp các Decorator cụ thể có thể can thiệp vào kết quả.
    /// </summary>
    public abstract class OrderPriceDecorator : IOrderPrice
    {
        protected readonly IOrderPrice _inner;

        protected OrderPriceDecorator(IOrderPrice inner)
        {
            _inner = inner;
        }

        public abstract decimal CalculateTotal();
    }
}
