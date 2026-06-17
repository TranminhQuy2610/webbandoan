using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace webbandoan.Hubs // Chú ý: sửa chính xác thành chữ thường theo đúng tên folder gốc của bạn
{
    public class OrderHub : Hub
    {
        // Hàm kết nối người dùng vào phòng đơn hàng riêng biệt
        public async Task JoinOrderGroup(string orderId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, orderId);
        }

        // Xử lý gửi tin nhắn Chat qua lại giữa khách và tài xế
        public async Task SendMessage(string orderId, string sender, string message)
        {
            await Clients.Group(orderId).SendAsync("ReceiveMessage", sender, message);
        }

        // Cập nhật vị trí GPS live của Shipper lên bản đồ khách
        public async Task UpdateLocation(string orderId, double lat, double lng, string durationText)
        {
            await Clients.Group(orderId).SendAsync("ReceiveLocation", lat, lng, durationText);
        }
    }
}