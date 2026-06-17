using Microsoft.EntityFrameworkCore;

namespace webbandoan.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Food> Foods { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Shipper> Shippers { get; set; }
        public DbSet<SystemConfig> SystemConfigs { get; set; }
        public DbSet<FoodVariant> FoodVariants { get; set; }
        // Thêm dòng này vào bên trong class AppDbContext của bạn
        public DbSet<Message> Messages { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            
            modelBuilder.Entity<Food>()
                .Property(f => f.Price)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Order>()
                .Property(o => o.TotalAmount)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Shipper)
                .WithMany(s => s.Orders)
                .HasForeignKey(o => o.ShipperID)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<SystemConfig>()
                .HasKey(sc => sc.ConfigKey);

            modelBuilder.Entity<OrderItem>()
                .Property(oi => oi.Price)
                .HasColumnType("decimal(18,2)");
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Cơm" },
                new Category { CategoryId = 2, CategoryName = "Phở & Bún" },
                new Category { CategoryId = 3, CategoryName = "Đồ uống" },
                new Category { CategoryId = 4, CategoryName = "Tráng miệng" },
                new Category { CategoryId = 5, CategoryName = "Ăn vặt" }
            );

            modelBuilder.Entity<Food>().HasData(
                new Food { FoodId = 1, CategoryId = 1, FoodName = "Cơm sườn nướng", Price = 45000m, Description = "Cơm nóng với sườn nướng than hồng, kèm rau sống và nước mắm pha.", Ingredients = "Sườn heo, cơm trắng, rau sống", ImageUrl = "https://images.unsplash.com/photo-1512058564366-18510be2db19?w=400" },
                new Food { FoodId = 2, CategoryId = 2, FoodName = "Phở bò tái", Price = 55000m, Description = "Phở bò truyền thống với nước dùng ninh xương 12 tiếng.", Ingredients = "Bánh phở, thịt bò, hành", ImageUrl = "https://images.unsplash.com/photo-1582878826629-29b7ad1cdc43?w=400" },
                new Food { FoodId = 3, CategoryId = 2, FoodName = "Bún chả Hà Nội", Price = 50000m, Description = "Bún chả đúng vị Hà Nội, chả miếng và chả viên nướng than.", Ingredients = "Bún, chả nướng, nước mắm", ImageUrl = "https://images.unsplash.com/photo-1529692236671-f1f6cf9683ba?w=400" },
                new Food { FoodId = 4, CategoryId = 3, FoodName = "Trà sữa trân châu", Price = 35000m, Description = "Trà sữa tự pha với trân châu đường đen dẻo mềm.", Ingredients = "Trà, sữa, trân châu", ImageUrl = "https://images.unsplash.com/photo-1558857563-b371033873b8?w=400" },
                new Food { FoodId = 5, CategoryId = 4, FoodName = "Bánh flan caramel", Price = 20000m, Description = "Bánh flan mềm mịn với lớp caramel đắng nhẹ.", Ingredients = "Trứng, sữa, caramel", ImageUrl = "https://images.unsplash.com/photo-1528975604071-b4dc52a2d18c?w=400" },
                new Food { FoodId = 6, CategoryId = 1, FoodName = "Cơm gà xối mỡ", Price = 42000m, Description = "Cơm gà Sài Gòn, gà giòn xối mỡ hành phi thơm lừng.", Ingredients = "Gà, cơm trắng, mỡ hành", ImageUrl = "https://images.unsplash.com/photo-1598103442097-8b74394b95c6?w=400" },
                new Food { FoodId = 7, CategoryId = 5, FoodName = "Khoai tây chiên", Price = 25000m, Description = "Khoai tây chiên giòn rụm với tương ớt cay nồng.", Ingredients = "Khoai tây, muối, dầu ăn", ImageUrl = "https://images.unsplash.com/photo-1576107232684-1279f390859f?w=400" },
                new Food { FoodId = 8, CategoryId = 3, FoodName = "Cà phê sữa đá", Price = 20000m, Description = "Cà phê pha phin truyền thống với sữa đặc ngọt ngào.", Ingredients = "Cà phê, sữa đặc, đá", ImageUrl = "https://images.unsplash.com/photo-1517701604599-bb29b565090c?w=400" }
            );
        }
    }
}