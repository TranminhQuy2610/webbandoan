using Microsoft.EntityFrameworkCore;
using webbandoan.Models;
using webbandoan.Repositories;
using webbandoan.Hubs; // Khớp với thư mục Hubs bạn mới tạo

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// SERVICES
// ==========================================
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Tránh vòng lặp khi serialize entity có navigation property
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.WriteIndented = true;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Đăng ký dịch vụ SignalR
builder.Services.AddSignalR();


// --- Database ---
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// --- Repository Pattern (Dependency Injection) ---
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IFoodRepository, FoodRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IReviewRepository, ReviewRepository>();
builder.Services.AddScoped<IShipperRepository, ShipperRepository>();
builder.Services.AddScoped<ISystemConfigRepository, SystemConfigRepository>();

// --- CORS CHUẨN - CHO PHÉP SIGNALR KẾT NỐI QUA NGROK ---
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins(
                "http://localhost:3000",
                "https://localhost:3000",
                "http://localhost:7007",
                "https://localhost:7007",
                "https://clause-accuracy-kangaroo.ngrok-free.dev" // Đã thêm link Ngrok của bạn vào đây
              )
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials(); // BẮT BUỘC PHẢI CÓ DÒNG NÀY ĐỂ CHẠY SIGNALR
    });
});

// ==========================================
// PIPELINE
// ==========================================
var app = builder.Build();

// Phục vụ file tĩnh từ wwwroot (index.html, css, js...)
app.UseDefaultFiles();
app.UseStaticFiles();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Chạy cơ chế CORS trước khi định tuyến phân quyền và Hub
app.UseCors();

app.UseAuthorization();
app.MapControllers();

// Ánh xạ đường dẫn Hub SignalR
app.MapHub<OrderHub>("/orderHub");
app.MapHub<ChatHub>("/chatHub");

app.Run();