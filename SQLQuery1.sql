CREATE DATABASE FoodOrderDB2;
GO
USE FoodOrderDB2;
GO
CREATE TABLE Categories (
    CategoryID INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(100) NOT NULL
);
CREATE TABLE Foods (
    FoodID INT IDENTITY(1,1) PRIMARY KEY,
    FoodName NVARCHAR(200) NOT NULL,
    Price DECIMAL(10,2) NOT NULL,
    Description NVARCHAR(500),
    ImageUrl NVARCHAR(255),
    CategoryID INT NOT NULL,
    FOREIGN KEY (CategoryID) REFERENCES Categories(CategoryID)
);
CREATE TABLE Users (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(100) NOT NULL UNIQUE,
    Password NVARCHAR(255) NOT NULL,
    Address NVARCHAR(255),
    Phone NVARCHAR(20)
);
CREATE TABLE Orders (
    OrderID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT NOT NULL,
    OrderDate DATETIME DEFAULT GETDATE(),
    TotalAmount DECIMAL(12,2),
    Status NVARCHAR(50),
    FOREIGN KEY (UserID) REFERENCES Users(UserID)
);
CREATE TABLE OrderItems (
    OrderItemID INT IDENTITY(1,1) PRIMARY KEY,
    OrderID INT NOT NULL,
    FoodID INT NOT NULL,
    Quantity INT NOT NULL,
    Price DECIMAL(10,2) NOT NULL,
    FOREIGN KEY (OrderID) REFERENCES Orders(OrderID),
    FOREIGN KEY (FoodID) REFERENCES Foods(FoodID)
);


-- 1. Thêm danh mục
INSERT INTO Categories (CategoryName) VALUES (N'Món Chính'), (N'Đồ Uống');

-- 2. Thêm món ăn (Giả sử CategoryID là 1 và 2)
INSERT INTO Foods (FoodName, Price, Description, ImageUrl, CategoryId)
VALUES 
(N'Bún Đậu Mắm Tôm', 55000, N'Đầy đủ topping', 'https://vcdn1-dulich.vnecdn.net/2022/09/14/Pho-bo-1-1663130541.jpg', 1),
(N'Trà Đào Cam Sả', 30000, N'Giải nhiệt mùa hè', 'https://phuclong.com.vn/uploads/dish/7f6b986872714a-tradaocamsa.png', 2);
select * from Foods
SELECT DB_NAME();

SET IDENTITY_INSERT Categories ON;
select * from Users
-- Chèn User (Lưu ý: Bỏ cột Email vì bảng của bạn không có cột này)
INSERT INTO Users (UserID, Username, Password, Address, Phone) 
VALUES (2, 'Admin', '123456', N'Hà Nội', '0987654321');
SET IDENTITY_INSERT Categories OFF;
SET IDENTITY_INSERT Users off;



-- 1. Thêm cột thành phần vào bảng Foods
ALTER TABLE Foods ADD Ingredients NVARCHAR(MAX);

-- 2. Tạo bảng Bình luận và Đánh giá
CREATE TABLE Reviews (
    ReviewID INT IDENTITY(1,1) PRIMARY KEY,
    FoodID INT NOT NULL,
    UserID INT NOT NULL,
    Content NVARCHAR(500),
    Rating INT CHECK (Rating >= 1 AND Rating <= 5),
    ReviewDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (FoodID) REFERENCES Foods(FoodID),
    FOREIGN KEY (UserID) REFERENCES Users(UserID)
);

-- 3. Cập nhật thử một món ăn có thành phần
UPDATE Foods SET Ingredients = N'Bún tươi, đậu hũ chiên giòn, mắm tôm thanh hóa, thịt luộc, chả cốm, rau thơm.' 
WHERE FoodID = 1;

select * from Reviews

select * from Foods

select * from Orders

select * from Users

ALTER TABLE Orders ADD 
    ReceiverName NVARCHAR(255),
    ReceiverPhone VARCHAR(20),
    ReceiverAddress NVARCHAR(500);


ALTER TABLE Orders ADD CONSTRAINT DF_Status DEFAULT 'Pending' FOR Status;

CREATE TABLE Shippers (
    ShipperID INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(200) NOT NULL,
    Phone VARCHAR(20) NOT NULL UNIQUE,
    Password NVARCHAR(255) NOT NULL,
    IsActive BIT DEFAULT 1 -- 1 là đang làm việc, 0 là đã nghỉ việc
);

-- 2. Cập nhật bảng Orders để phù hợp với quy trình giao hàng
ALTER TABLE Orders ADD 
    ShipperID INT NULL,                 
    PaymentMethod NVARCHAR(50) DEFAULT N'Cash', 
    IsPaid BIT DEFAULT 0,               
    Note NVARCHAR(500),                 
    CompletedDate DATETIME NULL;        

-- 3. Tạo liên kết giữa bảng Orders và Shippers
ALTER TABLE Orders 
ADD CONSTRAINT FK_Orders_Shippers FOREIGN KEY (ShipperID) REFERENCES Shippers(ShipperID);

-- 4. Thêm thử một tài khoản Shipper mẫu để bạn test đăng nhập
INSERT INTO Shippers (FullName, Phone, Password, IsActive) 
VALUES (N'Shipper Nội Bộ 01', '0911222333', '123456', 1);

CREATE TABLE SystemConfig (
    ConfigKey NVARCHAR(50) PRIMARY KEY,
    ConfigValue NVARCHAR(255) NOT NULL
);

-- Chèn mã bí mật mặc định (Bạn có thể đổi 'SHIPPER_2026' thành mã bạn muốn)
INSERT INTO SystemConfig (ConfigKey, ConfigValue) 
VALUES ('AdminSecretKey', 'SHIPPER_2026');

-- Thêm cột AdminCode vào bảng Shippers để lưu lại mã họ đã dùng (tùy chọn)
ALTER TABLE Shippers ADD UsedAdminCode NVARCHAR(50);

--lam



select * from Shippers

-- Đảm bảo nạp dữ liệu vào đúng bảng. Hãy đổi tên bảng "Foods" thành tên bảng thực tế của bạn nếu có khác biệt.

INSERT INTO Categories (CategoryName) 
VALUES (N'Salad');
SELECT * FROM Categories;

DELETE FROM Foods;
DELETE FROM Categories;

DBCC CHECKIDENT ('Categories', RESEED, 0);
DBCC CHECKIDENT ('Foods', RESEED, 0);

INSERT INTO Categories (CategoryName) VALUES 
(N'Bún Đậu Mắm Tôm'),   -- ID 1
(N'Cá Viên Chiên'),      -- ID 2
(N'Gà Rán & Fastfood'),  -- ID 3
(N'Bún Thịt Nướng'),     -- ID 4
(N'Cơm Chay'),           -- ID 5
(N'Trà Sữa & Sữa Chua'), -- ID 6
(N'Bánh Canh Cua'),      -- ID 7
(N'Mỳ Trộn Indomie'),    -- ID 8
(N'Mỳ Cay 7 Cấp Độ'),    -- ID 9
(N'Tré Trộn Bình Định'), -- ID 10
(N'Cà Phê & Trà Truyền Thống'), -- ID 11
(N'Cơm Tấm'),            -- ID 12
(N'Bánh Mì'),            -- ID 13
(N'Bánh Xèo & Bánh Khọt'),-- ID 14
(N'Ăn Vặt Đường Phố'),   -- ID 15
(N'Tráng Miệng & Chè');  -- ID 16

INSERT INTO Foods (FoodName, Price, Description, ImageUrl, CategoryID, Ingredients)
VALUES 
-- Category 1: Bún Đậu Mắm Tôm
(N'Bún Đậu Tá Lả Siêu To', 65000, N'Mẹt bún đậu đầy đủ nem chua rán, chả cốm, dồi sụn nướng.', 'images/bundau.png', 1, N'Bún tươi, đậu hũ, chả cốm, dồi sụn, nem chua, mắm tôm pha tắc'),
(N'Bún Đậu Thịt Chân Giò', 45000, N'Dành riêng cho tín đồ mê thịt chân giò luộc cuộn chắc nịch.', 'images/bundau_thit.png', 1, N'Bún, đậu hũ, thịt chân giò luộc, rau thơm'),

-- Category 2: Cá Viên Chiên
(N'Mẹt Cá Viên Chiên Mắm Tỏi', 50000, N'Thập cẩm viên chiên ngập sốt mắm tỏi kẹo kẹo, cay nồng.', 'images/cavien_mamtoi.png', 2, N'Cá viên, bò viên, tôm viên, đậu hũ phô mai, sốt mắm tỏi, đậu bắp'),
(N'Mẹt Ăn Vặt Khổng Lồ', 90000, N'Combo đầy đủ cho 2-3 người ăn thả ga.', 'images/cavien_combo.png', 2, N'Các loại viên chiên, xúc xích, hồ lô, khoai tây chiên'),

-- Category 3: Gà Rán & Fastfood
(N'Gà Rán Sốt Cay Hàn Quốc', 39000, N'Miếng gà giòn rụm bọc lớp sốt cay ngọt phủ mè chuẩn vị.', 'images/garan_sotcay.png', 3, N'Thịt gà, bột chiên xù, sốt cay Hàn Quốc, mè trắng'),
(N'Khoai Tây Chiên Lắc Phô Mai', 25000, N'Khoai tây sợi dài chiên giòn lắc đều bột phô mai mặn ngọt.', 'images/khoaitay_phomai.png', 3, N'Khoai tây, bột phô mai hảo hạng'),

-- Category 4: Bún Thịt Nướng
(N'Bún Thịt Nướng Chả Giò', 40000, N'Thịt nướng tiền mắm đậm đà, chả giò giòn tan.', 'images/bunthitnuong.png', 4, N'Bún, thịt heo nướng, chả giò, rau sống, đồ chua, mắm chua ngọt'),

-- Category 5: Cơm Chay
(N'Cơm Chiên Dương Châu Chay', 35000, N'Cơm chiên hạt tơi xốp kết hợp rau củ thanh đạm.', 'images/comchaychien.png', 5, N'Cơm, chả lụa chay, cà rốt, đậu bắp, sườn non chay'),
(N'Đậu Hũ Kho Nấm Rơm Chay', 30000, N'Đậu hũ mềm thấm vị kho cùng nấm rơm mọng nước.', 'images/comchaynam.png', 5, N'Đậu hũ, nấm rơm, nước tương, tiêu xanh'),

-- Category 6: Trà Sữa & Sữa Chua
(N'Trà Sữa Trân Châu Đường Đen', 35000, N'Vị trà sữa béo ngậy kết hợp trân châu n nấu đường đen dẻo ngọt.', 'images/trasua_duongden.png', 6, N'Trà đen, sữa béo, trân châu, si rô đường đen'),
(N'Sữa Chua Trân Châu Hạ Long', 30000, N'Sữa chua chua ngọt ăn kèm cốt dừa trân châu nóng hổi.', 'images/suachua_halong.png', 6, N'Sữa chua lên men, cốt dừa, trân châu trắng'),

-- Category 7: Bánh Canh Cua
(N'Bánh Canh Cua Đặc Biệt', 55000, N'Nước súp sền sệt, ngập tràn thịt cua tươi, tôm và huyết.', 'images/banhcanhcua.png', 7, N'Sợi bánh canh bột lọc, thịt cua bóc sẵn, tôm, chả cua, huyết, trứng cút'),

-- Category 8: Mỳ Trộn Indomie
(N'Mỳ Trộn Indomie Sốt Đặc Biệt', 35000, N'Mỳ Indomie huyền thoại trộn tóp mỡ, trứng lòng đào siêu cuốn.', 'images/indomie.png', 8, N'Mỳ Indomie, trứng ốp la lòng đào, xúc xích, xá xíu, tóp mỡ hành phi'),

-- Category 9: Mỳ Cay 7 Cấp Độ
(N'Mỳ Cay Hải Sản Cấp Độ 2', 49000, N'Nước súp hải sản chua cay chuẩn vị súp Kimchi Hàn Quốc.', 'images/mycay_haisan.png', 9, N'Mỳ Koreno, tôm, mực, cá viên, kim chi, nấm kim châm, rau bông cải'),

-- Category 10: Tré Trộn Bình Định
(N'Tré Trộn Chả Thập Cẩm', 60000, N'Món ăn vặt "quốc dân" chua cay mặn ngọt bùng nổ vị giác.', 'images/tretron.png', 10, N'Tré Bình Định, chả lụa, chả tai heo, nem chua, dưa leo, muối ớt tây ninh, rau răm'),

-- Category 11: Cà Phê & Trà Truyền Thống
(N'Cà Phê Sữa Đá Sài Gòn', 25000, N'Cà phê rang xay nguyên chất pha phin đậm đặc cuộn sữa thọ.', 'images/caphesuada.png', 11, N'Hạt cà phê Robusta, sữa đặc, đá viên'),
(N'Trà Măng Cụt Muối Ớt', 35000, N'Món nước giải nhiệt độc lạ, chua ngọt thanh mát.', 'images/tramangcut.png', 11, N'Cốt trà lài, măng cụt tươi, muối ớt'),

-- Category 12: Cơm Tấm
(N'Cơm Tấm Sườn Cốt Lết', 45000, N'Sườn cốt lết nướng than hồng thơm nức mũi.', 'images/comtamsuon.png', 12, N'Gạo tấm, sườn heo mắm mật ong, nước mắm kẹo, mỡ hành'),

-- Category 13: Bánh Mì
(N'Bánh Mì Ô Đầy Đủ Thịt Chả', 25000, N'Bánh mì vỏ giòn rụm, đặc ruột ngập tràn các loại bơ patê.', 'images/banhmipate.png', 13, N'Bánh mì, patê gan, bơ trứng gà, chả lụa, thịt nguội, đồ chua, ngò rí'),

-- Category 14: Bánh Xèo & Bánh Khọt
(N'Bánh Xèo Tôm Nhảy Miền Trung', 45000, N'Vỏ bánh đổ giòn mỏng, tôm đất tươi rói ngọt lịm.', 'images/banhxeo.png', 14, N'Bột bánh xèo, tôm đất, giá đỗ, rau cải con, bánh tráng cuốn');

-- 1. Xóa tài khoản trùng số điện thoại nếu có để tránh lỗi ràng buộc UNIQUE
DELETE FROM Shippers WHERE Phone = '0909123456';

-- 2. Thêm mới một tài khoản Shipper chuẩn chỉnh để Lâm chạy Demo đồ án
INSERT INTO Shippers (FullName, Phone, Password, IsActive, UsedAdminCode) 
VALUES (
    N'Lâm Hồng Lam - Shipper Pro', -- Họ tên Shipper
    '0909123456',                  -- Số điện thoại dùng làm Username đăng nhập
    '123456',                      -- Mật khẩu đăng nhập
    1,                             -- Trạng thái đang hoạt động
    'SHIPPER_2026'                 -- Mã bí mật Admin cấp phép
);

-- 3. Kiểm tra lại danh sách để chắc chắn tài khoản đã nằm trong hệ thống
SELECT * FROM Shippers 

CREATE TABLE Messages (
    MessageId INT PRIMARY KEY IDENTITY(1,1),
    SenderId INT NOT NULL,
    ReceiverId INT NOT NULL,
    MessageText NVARCHAR(MAX) NOT NULL,
    CreatedAt DATETIME DEFAULT GETDATE(),
    IsRead BIT DEFAULT 0
);
select * from Users
select * from Foods



CREATE TABLE Messages (
    MessageId INT PRIMARY KEY IDENTITY(1,1),
    SenderId NVARCHAR(150) NOT NULL,    -- Đổi sang NVARCHAR để lưu được cả 'user_2_Admin' hoặc 'guest_abc123'
    ReceiverId NVARCHAR(150) NOT NULL,  -- Đổi sang NVARCHAR để đồng bộ bộ lọc nhận
    MessageText NVARCHAR(MAX) NOT NULL,
    CreatedAt DATETIME DEFAULT GETDATE(),
    IsRead BIT DEFAULT 0
);
DROP TABLE Messages
-- Kiểm tra lại để chắc chắn dữ liệu Users đã có Admin
SELECT * FROM Messages

-- Thêm các cột còn thiếu vào bảng Orders bằng tay
ALTER TABLE [Orders] ADD [CompletedDate] DATETIME2 NULL;
ALTER TABLE [Orders] ADD [IsPaid] BIT NOT NULL DEFAULT 0;
ALTER TABLE [Orders] ADD [Note] NVARCHAR(MAX) NULL;
ALTER TABLE [Orders] ADD [PaymentMethod] NVARCHAR(MAX) NULL;
ALTER TABLE [Orders] ADD [ShipperID] INT NULL;