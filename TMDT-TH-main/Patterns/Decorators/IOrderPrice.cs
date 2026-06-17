namespace webbandoan.Patterns.Decorators
{
    /// <summary>
    /// IOrderPrice - Component Interface cho Decorator Pattern.
    /// Mọi thành phần tính giá đều phải implement interface này.
    /// </summary>
    public interface IOrderPrice
    {
        decimal CalculateTotal();
    }
}
