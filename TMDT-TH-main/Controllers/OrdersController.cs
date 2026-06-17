using Microsoft.AspNetCore.Mvc;
using webbandoan.Models;
using webbandoan.Services;
using webbandoan.DTOs;
using webbandoan.Patterns;
using webbandoan.Patterns.Decorators;
using webbandoan.Repositories;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Http;

namespace webbandoan.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IFoodRepository _foodRepository;
        private readonly IConfiguration _configuration;

        public OrdersController(IOrderRepository orderRepository, IFoodRepository foodRepository, IConfiguration configuration)
        {
            _orderRepository = orderRepository;
            _foodRepository = foodRepository;
            _configuration = configuration;
        }

        // =============================================================
        // POST /api/Orders/checkout
        // =============================================================
        [HttpPost("checkout")]
        public async Task<IActionResult> Checkout([FromBody] CheckoutRequestDto dto)
        {
            if (dto.UserId <= 0)
                return Unauthorized(new { message = "Bạn cần đăng nhập để đặt hàng!" });

            if (dto.Items == null || !dto.Items.Any())
                return BadRequest(new { message = "Giỏ hàng của bạn đang trống!" });

            if (string.IsNullOrWhiteSpace(dto.ReceiverName) ||
                string.IsNullOrWhiteSpace(dto.ReceiverPhone) ||
                string.IsNullOrWhiteSpace(dto.ReceiverAddress))
                return BadRequest(new { message = "Vui lòng điền đầy đủ thông tin giao hàng!" });

            var paymentProcessor = PaymentFactory.GetPaymentMethod(dto.PaymentMethod);
            string paymentMessage = paymentProcessor.Process();

            var order = new Order
            {
                UserID = dto.UserId,
                OrderDate = DateTime.Now,
                ReceiverName = dto.ReceiverName,
                ReceiverPhone = dto.ReceiverPhone,
                ReceiverAddress = dto.ReceiverAddress,
                // COD thì chờ duyệt (Pending), Bank/VNPAY thì chờ thanh toán (Awaiting Payment)
                Status = (dto.PaymentMethod == "Bank" || dto.PaymentMethod == "VNPAY") ? "Awaiting Payment" : "Pending",
                PaymentMethod = dto.PaymentMethod,
                Note = dto.Note,
                IsPaid = false,
                TotalAmount = 0
            };

            await _orderRepository.AddAsync(order);
            await _orderRepository.SaveChangesAsync();

            decimal subtotal = 0;
            var orderItemsList = new List<OrderItem>();

            foreach (var cartItem in dto.Items)
            {
                if (cartItem.Quantity <= 0)
                    return BadRequest(new { message = $"Số lượng không hợp lệ cho sản phẩm ID {cartItem.FoodId}" });

                var food = await _foodRepository.GetByIdAsync(cartItem.FoodId);
                if (food == null)
                    return BadRequest(new { message = $"Sản phẩm ID {cartItem.FoodId} không tồn tại!" });

                decimal finalItemPrice = cartItem.Price;
                if (finalItemPrice < food.Price)
                {
                    finalItemPrice = food.Price;
                }

                var item = new OrderItem
                {
                    OrderID = order.OrderID,
                    FoodID = cartItem.FoodId,
                    Quantity = cartItem.Quantity,
                    Price = finalItemPrice
                };
                orderItemsList.Add(item);
                subtotal += item.Quantity * finalItemPrice;
            }

            order.OrderItems = orderItemsList;

            IOrderPrice orderPrice = new BaseOrderPrice(subtotal);
            if (dto.DiscountTypes != null)
            {
                var limitedDiscounts = dto.DiscountTypes.Distinct().Take(2);
                foreach (var discount in limitedDiscounts)
                {
                    orderPrice = discount switch
                    {
                        "Holiday" => new HolidayDiscountDecorator(orderPrice),
                        "Student" => new StudentDiscountDecorator(orderPrice),
                        _ => orderPrice
                    };
                }
            }

            order.TotalAmount = (decimal)orderPrice.CalculateTotal();

            _orderRepository.Update(order);
            await _orderRepository.SaveChangesAsync();

            string appliedDiscounts = (dto.DiscountTypes != null && dto.DiscountTypes.Any())
                ? string.Join("+", dto.DiscountTypes.Distinct())
                : "None";

            LoggerSingleton.Instance.Log(
                $"[ORDER] UserID={dto.UserId} đặt hàng thành công. Đơn hàng #{order.OrderID}. Tổng gốc={subtotal:N0}, Mã giảm=[{appliedDiscounts}], Sau giảm={order.TotalAmount:N0}");

            if (dto.PaymentMethod == "VNPAY")
            {
                string vnpayUrl = GenerateVNPAYUrl(order.OrderID, (double)order.TotalAmount, HttpContext);
                return Ok(new
                {
                    message = "Khởi tạo cổng thanh toán VNPAY thành công!",
                    paymentMethod = "VNPAY",
                    paymentUrl = vnpayUrl,
                    orderId = order.OrderID
                });
            }

            return Ok(new
            {
                message = paymentMessage,
                orderId = order.OrderID,
                total = order.TotalAmount,
                discountApplied = subtotal - order.TotalAmount,
                receiver = order.ReceiverName
            });
        }

        // =============================================================
        // GET /api/Orders/vnpay-return
        // =============================================================
        [HttpGet("vnpay-return")]
        public async Task<IActionResult> VnpayReturn()
        {
            var queries = HttpContext.Request.Query;

            string responseCode = queries["vnp_ResponseCode"].ToString() ?? "";
            string orderIdStr = queries["vnp_TxnRef"].ToString() ?? "";

            if (responseCode == "00")
            {
                if (int.TryParse(orderIdStr, out int orderId))
                {
                    var order = await _orderRepository.GetByIdAsync(orderId);
                    if (order != null)
                    {
                        order.Status = "Confirmed"; // Đã thanh toán xong chuyển sang Confirmed để chuẩn bị giao
                        order.IsPaid = true;
                        _orderRepository.Update(order);
                        await _orderRepository.SaveChangesAsync();

                        LoggerSingleton.Instance.Log($"[VNPAY SUCCESS] Đơn hàng #{orderId} thanh toán trực tuyến thành công.");
                    }
                }
                else
                {
                    LoggerSingleton.Instance.Log($"[VNPAY ERROR] Không thể ép kiểu mã đơn hàng: {orderIdStr}");
                    return Redirect("/cart.html?payment=fail");
                }

                return Redirect("/history.html?payment=success");
            }

            return Redirect("/cart.html?payment=fail");
        }

        // =============================================================
        // GET /api/Orders?userId=X
        // =============================================================
        [HttpGet]
        public async Task<IActionResult> GetOrders([FromQuery] int userId)
        {
            if (userId <= 0)
                return BadRequest(new { message = "UserId không hợp lệ" });
            try
            {
                var userOrders = await _orderRepository.GetOrdersByUserIdAsync(userId);

                if (userOrders == null || !userOrders.Any())
                {
                    return Ok(new List<object>());
                }

                var resultList = new List<object>();

                foreach (var o in userOrders)
                {
                    var itemsList = new List<object>();
                    if (o.OrderItems != null)
                    {
                        foreach (var oi in o.OrderItems)
                        {
                            itemsList.Add(new
                            {
                                FoodName = (oi.Food != null) ? oi.Food.FoodName : (oi.FoodID > 0 ? "Món ăn #" + oi.FoodID : "N/A"),
                                oi.Quantity,
                                oi.Price
                            });
                        }
                    }

                    resultList.Add(new
                    {
                        o.OrderID,
                        o.UserID,
                        o.ReceiverName,
                        o.ReceiverPhone,
                        o.ReceiverAddress,
                        o.OrderDate,
                        o.TotalAmount,
                        o.Status,
                        o.ShipperID, // Trả thêm ShipperID để client biết đơn đã có người giao chưa
                        OrderItems = itemsList
                    });
                }

                return Ok(resultList);
            }
            catch (Exception ex)
            {
                LoggerSingleton.Instance.Log($"[ERROR] GetOrders userId={userId}: {ex.Message}");
                return StatusCode(500, new { message = "Lỗi hệ thống, vui lòng thử lại!" });
            }
        }

        // =============================================================
        // GET /api/Orders/all-orders
        // =============================================================
        [HttpGet("all-orders")]
        public async Task<IActionResult> GetAllOrders()
        {
            try
            {
                var allOrders = await _orderRepository.GetAllOrdersWithDetailsAsync();

                if (allOrders == null || !allOrders.Any())
                {
                    return Ok(new List<object>());
                }

                var resultList = new List<object>();

                foreach (var o in allOrders)
                {
                    var itemsList = new List<object>();
                    if (o.OrderItems != null)
                    {
                        foreach (var oi in o.OrderItems)
                        {
                            itemsList.Add(new
                            {
                                FoodName = oi.Food != null ? oi.Food.FoodName : (oi.FoodID > 0 ? "Món ăn #" + oi.FoodID : "N/A"),
                                oi.Quantity,
                                oi.Price
                            });
                        }
                    }

                    resultList.Add(new
                    {
                        o.OrderID,
                        o.UserID,
                        o.ReceiverName,
                        o.ReceiverPhone,
                        o.ReceiverAddress,
                        o.OrderDate,
                        o.TotalAmount,
                        o.Status,
                        o.ShipperID,
                        OrderItems = itemsList
                    });
                }

                return Ok(resultList);
            }
            catch (Exception ex)
            {
                LoggerSingleton.Instance.Log($"[ERROR] GetAllOrders: {ex.Message}");
                return StatusCode(500, new { message = "Lỗi hệ thống!" });
            }
        }

        // =============================================================
        // PUT /api/Orders/admin-update-status/{orderId}
        // =============================================================
        [HttpPut("admin-update-status/{orderId}")]
        public async Task<IActionResult> AdminUpdateOrderStatus(int orderId, [FromQuery] string newStatus)
        {
            var validStatuses = new[] { "Pending", "Awaiting Payment", "Confirmed", "Delivering", "Completed", "Cancelled" };
            if (!validStatuses.Contains(newStatus))
                return BadRequest(new { message = $"Trạng thái '{newStatus}' không hợp lệ!" });

            var order = await _orderRepository.GetByIdAsync(orderId);
            if (order == null) return NotFound(new { message = "Không tìm thấy đơn hàng!" });

            string oldStatus = order.Status;
            order.Status = newStatus;
            _orderRepository.Update(order);
            await _orderRepository.SaveChangesAsync();

            LoggerSingleton.Instance.Log($"[ADMIN] Đơn #{orderId}: {oldStatus} → {newStatus}");
            return Ok(new { message = "Cập nhật trạng thái thành công!" });
        }

        // =============================================================
        // PUT /api/Orders/cancel/{orderId}
        // =============================================================
        [HttpPut("cancel/{orderId}")]
        public async Task<IActionResult> CancelOrder(int orderId, [FromQuery] int userId)
        {
            if (userId <= 0)
                return Unauthorized(new { message = "Bạn cần đăng nhập!" });

            var allUserOrders = await _orderRepository.GetOrdersByUserIdAsync(userId);
            if (allUserOrders == null) return NotFound(new { message = "Không tìm thấy đơn hàng!" });

            var order = allUserOrders.FirstOrDefault(o => o.OrderID == orderId);

            if (order == null)
                return NotFound(new { message = "Không tìm thấy đơn hàng!" });

            if (order.Status != "Pending" && order.Status != "Awaiting Payment")
                return BadRequest(new { message = "Đơn hàng này không thể hủy (đang xử lý hoặc đã giao)!" });

            order.Status = "Cancelled";
            _orderRepository.Update(order);
            await _orderRepository.SaveChangesAsync();

            LoggerSingleton.Instance.Log($"[CANCEL] UserID={userId} hủy đơn #{orderId}");
            return Ok(new { message = "Đã hủy đơn hàng thành công!" });
        }

        // =============================================================
        // SỬA LỖI LOGIC: GET /api/Orders/shipper-pending
        // Lấy toàn bộ đơn sẵn sàng giao (Bao gồm COD đã duyệt 'Pending' và Online đã trả tiền 'Confirmed')
        // =============================================================
        [HttpGet("shipper-pending")]
        public async Task<IActionResult> GetShipperOrders()
        {
            try
            {
                var allOrders = await _orderRepository.GetAllOrdersWithDetailsAsync();
                if (allOrders == null || !allOrders.Any())
                {
                    return Ok(new List<object>());
                }

                // SỬA: Shipper có thể thấy đơn COD (Pending) HOẶC đơn Đã chuyển khoản (Confirmed) mà CHƯA có ai nhận (ShipperID == null hoặc <= 0)
                var pendingJobs = allOrders
                    .Where(o => (o.Status == "Pending" || o.Status == "Confirmed") && (o.ShipperID == null || o.ShipperID <= 0))
                    .Select(o => new
                    {
                        o.OrderID,
                        o.ReceiverName,
                        o.ReceiverPhone,
                        o.ReceiverAddress,
                        o.TotalAmount,
                        o.Status,
                        o.OrderDate,
                        PaymentMethod = o.PaymentMethod // Thêm phương thức thanh toán để shipper biết có cần thu tiền hộ không
                    });

                return Ok(pendingJobs);
            }
            catch (Exception ex)
            {
                LoggerSingleton.Instance.Log($"[ERROR] GetShipperOrders: {ex.Message}");
                return StatusCode(500, new { message = "Lỗi hệ thống khi lấy đơn cho Shipper!" });
            }
        }

        // =============================================================
        // TỐI ƯU LUỒNG: PUT /api/Orders/admin-assign-shipper/{orderId}
        // =============================================================
        [HttpPut("admin-assign-shipper/{orderId}")]
        public async Task<IActionResult> AdminAssignShipper(int orderId, [FromQuery] int shipperId)
        {
            if (shipperId <= 0)
                return BadRequest(new { message = "Mã Shipper không hợp lệ!" });

            var order = await _orderRepository.GetByIdAsync(orderId);
            if (order == null) return NotFound(new { message = "Không tìm thấy đơn hàng!" });

            if (order.Status == "Cancelled" || order.Status == "Completed")
                return BadRequest(new { message = "Đơn hàng đã hoàn thành hoặc đã hủy, không thể giao!" });

            order.ShipperID = shipperId;
            order.Status = "Delivering"; // Chuyển sang trạng thái Đang giao hàng

            _orderRepository.Update(order);
            await _orderRepository.SaveChangesAsync();

            LoggerSingleton.Instance.Log($"[ADMIN] Gán Shipper ({shipperId}) cho đơn #{orderId}. Trạng thái -> Delivering");
            return Ok(new { message = "Đã gán Shipper và đổi trạng thái sang 'Delivering' thành công!" });
        }

        // =============================================================
        // SỬA LỖI LOGIC: POST /api/Orders/shipper-update/{id}
        // =============================================================
        [HttpPost("shipper-update/{id}")]
        public async Task<IActionResult> ShipperUpdateStatus(int id, [FromQuery] string status)
        {
            // SỬA: Khi đã đi giao (Delivering) thì shipper chỉ được update lên "Completed" (Thành công) hoặc "Failed" (Thất bại)
            var allowedShipperStatuses = new[] { "Completed", "Failed" };
            if (string.IsNullOrEmpty(status) || !allowedShipperStatuses.Contains(status))
                return BadRequest(new { message = "Shipper chỉ được cập nhật trạng thái 'Completed' hoặc 'Failed'!" });

            var order = await _orderRepository.GetByIdAsync(id);
            if (order == null) return NotFound(new { message = "Không tìm thấy đơn hàng!" });

            if (order.Status != "Delivering")
                return BadRequest(new { message = "Đơn hàng này chưa được phân phối đi giao (Không ở trạng thái Delivering)!" });

            order.Status = status;

            if (status == "Completed")
            {
                order.CompletedDate = DateTime.Now;
                order.IsPaid = true; // Nếu là COD thì lúc này đã thu tiền, nếu là VNPAY thì đã true từ trước
            }

            _orderRepository.Update(order);
            await _orderRepository.SaveChangesAsync();

            LoggerSingleton.Instance.Log($"[SHIPPER] Cập nhật đơn #{id} → {status}");
            return Ok(new { message = $"Cập nhật trạng thái đơn hàng sang '{status}' thành công!" });
        }

        // =============================================================
        // VNPAY GENERATOR & HELPER CLASSES (Giữ nguyên)
        // =============================================================
        [NonAction]
        private string GenerateVNPAYUrl(int orderId, double totalAmount, HttpContext context)
        {
            var vnpayConfig = _configuration.GetSection("Vnpay");
            string tmnCode = vnpayConfig["TmnCode"] ?? "";
            string hashSecret = vnpayConfig["HashSecret"] ?? "";
            string baseUrl = vnpayConfig["BaseUrl"] ?? "";
            string returnUrl = vnpayConfig["ReturnUrl"] ?? "";

            var sortedArgs = new MichaelSortedDictionary<string, string>(StringComparer.Ordinal);
            sortedArgs.Add("vnp_Version", "2.1.0");
            sortedArgs.Add("vnp_Command", "pay");
            sortedArgs.Add("vnp_TmnCode", tmnCode);
            sortedArgs.Add("vnp_Locale", "vn");
            sortedArgs.Add("vnp_CurrCode", "VND");
            sortedArgs.Add("vnp_TxnRef", orderId.ToString());
            sortedArgs.Add("vnp_OrderInfo", "Thanh toan don hang hfood #" + orderId);
            sortedArgs.Add("vnp_OrderType", "other");
            sortedArgs.Add("vnp_Amount", ((long)Math.Round(totalAmount * 100)).ToString());
            sortedArgs.Add("vnp_ReturnUrl", returnUrl);
            sortedArgs.Add("vnp_IpAddr", context.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1");
            sortedArgs.Add("vnp_CreateDate", DateTime.Now.ToString("yyyyMMddHHmmss"));
            sortedArgs.Add("vnp_ExpireDate", DateTime.Now.AddMinutes(15).ToString("yyyyMMddHHmmss"));

            StringBuilder signData = new StringBuilder();
            StringBuilder urlBuilder = new StringBuilder(baseUrl + "?");

            foreach (var kvp in sortedArgs)
            {
                signData.Append(WebUtility.UrlEncode(kvp.Key) + "=" + WebUtility.UrlEncode(kvp.Value) + "&");
                urlBuilder.Append(WebUtility.UrlEncode(kvp.Key) + "=" + WebUtility.UrlEncode(kvp.Value) + "&");
            }

            if (signData.Length > 0) signData.Length--;

            string secureHash = "";
            using (var hmac = new HMACSHA512(Encoding.UTF8.GetBytes(hashSecret)))
            {
                byte[] hashValue = hmac.ComputeHash(Encoding.UTF8.GetBytes(signData.ToString()!));
                secureHash = BitConverter.ToString(hashValue).Replace("-", "").ToLower();
            }

            urlBuilder.Append("vnp_SecureHash=" + secureHash);
            return urlBuilder.ToString();
        }

        private class MichaelSortedDictionary<TKey, TValue> : SortedDictionary<TKey, TValue> where TKey : notnull
        {
            public MichaelSortedDictionary(IComparer<TKey> comparer) : base(comparer) { }
        }
    }
}