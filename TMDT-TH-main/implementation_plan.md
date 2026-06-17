# Kế hoạch Triển khai (Implementation Plan)

Mục tiêu: Đưa dự án webbandoan.sln lên một cấu trúc chuẩn và linh hoạt hơn bằng cách triển khai Repository Pattern để quản lý dữ liệu và Decorator Pattern để xử lý logic giảm giá phức tạp. Cả hai tính năng mới này thay thế hoặc nâng cấp dần các Pattern đã có mà không làm hỏng tính năng hiện tại.

## User Review Required
> [!IMPORTANT]
> **Thứ tự thực hiện:** Chuyên gia hệ thống đề xuất bắt buộc phải thực hiện **Giai đoạn 1 (Repository Pattern)** trước. Sau khi phần quản lý DB hoàn tất mới tiếp tục làm **Giai đoạn 2 (Decorator Pattern)**.

---

## Giai đoạn 1: Triển khai Repository Pattern (`Repository_Data`)

Tách lớp truy cập dữ liệu ra khỏi Controllers. 

### Các bước dự kiến
1. **Tạo Generic Repository**:
   - `IRepository<T>` interface: Chứa các CRUD cơ bản (`GetAll`, `GetById`, `Add`, `Update`, `Delete`).
   - `Repository<T>` class: Định nghĩa cụ thể các hàm trên và tương tác thẳng với `AppDbContext`.
2. **Tạo Specific Repositories** (tùy chọn nhưng nên có):
   - `IFoodRepository` / `FoodRepository`: Thêm các hàm như lọc món ăn theo category...
   - `IOrderRepository` / `OrderRepository`: Thêm các hàm như lấy Order kèm OrderItems.
3. **Đăng ký Services (Dependency Injection)**:
   - Trong `Program.cs`, thêm `builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));`
   - Đăng ký cụ thể: `builder.Services.AddScoped<IFoodRepository, FoodRepository>();`
4. **Refactor Controllers**:
   - Thay thế `AppDbContext` bằng `IRepository<Food>` hoặc `IFoodRepository` tại `FoodsController`. Tương tự với các Controller khác.

---

## Giai đoạn 2: Triển khai Decorator Pattern (`Decorator_Discount`)

Thay thế Strategy Pattern hiện tại trong việc tính Giá trị đơn hàng (TotalAmount) để hỗ trợ áp dụng đồng thời nhiều khuyến mãi.

### Các bước dự kiến
1. **Tạo Interface Component gốc**:
   - `IOrderPrice`: Chứa phương thức `decimal CalculateTotal()`.
2. **Khai báo Core Component**:
   - `BaseOrderPrice`: Tính tổng tiền gốc (SubTotal) từ giá và số lượng món ăn.
3. **Khai báo Decorator Base**:
   - Lớp `OrderPriceDecorator : IOrderPrice` nhận vào 1 đối tượng `IOrderPrice`.
4. **Tạo các Concrete Decorators** (Các loại mã giảm):
   - `HolidayDiscountDecorator`: Giảm X% giá trị.
   - `StudentDiscountDecorator`: Giảm Y% giá trị.
   - Tiềm năng thêm `FreeshipDecorator`, `VoucherDecorator`...
5. **Cập nhật `OrdersController`**:
   - Tại API `Checkout()`, thay đổi biến `discountType` thành một danh sách (List hoặc mảng string) chứa các loại mã giảm giá đang áp dụng. Dùng logic lặp để bọc (wrap) `BaseOrderPrice` bằng các `Decorator` tương ứng, ra được giá cuối.

---

## Verification Plan
1. **Kiểm tra Repository_Data**: 
   - Sau khi Refactor `FoodsController`, gọi thử API GET GetAllFoods, POST AddFood xem có lấy được dữ liệu hệt như cũ không.
2. **Kiểm tra Decorator_Discount**:
   - Gửi request `Checkout` với 2 loại giảm giá trở lên (vd: vừa gửi mã Holiday vừa gửi mã Student). Kiểm tra kết quả TotalAmount trả về có đúng bằng chuỗi giảm giá lồng nhau hay không. Yêu cầu log tiền giảm ra Console.
