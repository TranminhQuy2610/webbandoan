using webbandoan.Services; 

namespace webbandoan.Patterns
{
    public class PaymentFactory
    {
        public static IPayment GetPaymentMethod(string method)
        {
            // Vẫn dùng Singleton để ghi log
            LoggerSingleton.Instance.Log($"[FACTORY] Đang tạo đối tượng thanh toán: {method}");

            return method switch
            {
                "Bank" => new BankPayment(),
                "Momo" => new MomoPayment(),
                _ => new CODPayment()
            };
        }
    }
}