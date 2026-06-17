using webbandoan.Services; 

namespace webbandoan.Patterns
{
    // Interface Strategy
    public interface IPricingStrategy
    {
        decimal CalculatePrice(decimal originalPrice);
    }

    // Các chiến lược cụ thể
    public class DefaultPricing : IPricingStrategy
    {
        public decimal CalculatePrice(decimal originalPrice) => originalPrice;
    }

    public class HolidayPricing : IPricingStrategy
    {
        public decimal CalculatePrice(decimal originalPrice) => originalPrice * 0.8m; 
    }

    public class StudentPricing : IPricingStrategy
    {
        public decimal CalculatePrice(decimal originalPrice) => originalPrice * 0.9m; 
    }
}