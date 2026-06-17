namespace webbandoan.Services
{
    public class CODPayment : IPayment
    {
        public string Process() => "Đơn hàng đã được ghi nhận. Vui lòng thanh toán tiền mặt khi nhận hàng!";
    }

    public class BankPayment : IPayment
    {
        public string Process() => "Vui lòng chuyển khoản vào STK: 123456789 (Vietcombank) - Chủ TK: APP FOOD. Nội dung: [Số điện thoại của bạn]";
    }
    public class MomoPayment : IPayment
    {
        public string Process() => "Thanh toán Momo thành công!";
    }
}
