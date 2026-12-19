using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data
{
    // DbContext đại diện cho phiên làm việc với cơ sở dữ liệu SQL Server (Đủ 6 bảng cốt lõi đồ án)
    public class SupermarketDbContext : DbContext
    {
        public SupermarketDbContext(DbContextOptions<SupermarketDbContext> options) : base(options) { }

        // Khai báo đầy đủ 6 bảng cốt lõi của hệ thống Siêu thị Mini
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }

        // Cấu hình ràng buộc và dữ liệu mồi ban đầu (Data Seeding - Chuẩn 15 dòng mỗi bảng)
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            modelBuilder.Entity<Product>()
                .HasIndex(p => p.Barcode)
                .IsUnique();

            modelBuilder.Entity<Customer>(entity =>
            {
                entity.Property(c => c.RewardPoints).HasDefaultValue(0);
                entity.Property(c => c.MembershipRank).HasDefaultValue("Chuẩn");
            });

            // 1. Nạp sẵn 15 danh mục nhóm hàng Siêu thị Mini Rau sạch Đà Lạt Farm vào bảng Categories
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Rau ăn lá hữu cơ Đà Lạt", Description = "Xà lách thủy canh, cải bó xôi, cải ngọt chuẩn VietGAP" },
                new Category { CategoryId = 2, CategoryName = "Củ quả tươi Đà Lạt", Description = "Cà rốt, khoai tây hồng, củ dền đỏ, su hào tươi" },
                new Category { CategoryId = 3, CategoryName = "Rau gia vị & Thảo mộc", Description = "Hương thảo, mùi tây, ngò rí, hành lá, húng quế" },
                new Category { CategoryId = 4, CategoryName = "Nấm tươi các loại", Description = "Nấm đùi gà, nấm kim châm, nấm bào ngư trắng Đà Lạt" },
                new Category { CategoryId = 5, CategoryName = "Trái cây đặc sản Đà Lạt", Description = "Dâu tây giống Nhật, bơ sáp 034, hồng giòn cao nguyên" },
                new Category { CategoryId = 6, CategoryName = "Cà chua & Dưa leo thủy canh", Description = "Cà chua bi đỏ, cà chua beef, dưa leo baby giòn ngọt" },
                new Category { CategoryId = 7, CategoryName = "Ớt chuông & Rau màu cao cấp", Description = "Ớt chuông 3 màu, bông cải xanh, bông cải trắng" },
                new Category { CategoryId = 8, CategoryName = "Khoai lang & Nông sản củ", Description = "Khoai lang mật Tà Nung, khoai môn sáp Lâm Đồng" },
                new Category { CategoryId = 9, CategoryName = "Hoa Atiso & Trà thảo dược", Description = "Bông atiso tươi loại 1, trà atiso túi lọc, trà hoa cúc" },
                new Category { CategoryId = 10, CategoryName = "Mứt & Trái cây sấy Đà Lạt", Description = "Hồng treo gió, dâu tây sấy dẻo, khoai lang sấy giòn" },
                new Category { CategoryId = 11, CategoryName = "Nước ép & Sinh tố nguyên chất", Description = "Nước cốt dâu tằm, nước ép chanh dây, siro atiso" },
                new Category { CategoryId = 12, CategoryName = "Sữa tươi & Sữa hạt nông trại", Description = "Sữa tươi thanh trùng Đà Lạt Milk, sữa đậu nành, sữa bắp" },
                new Category { CategoryId = 13, CategoryName = "Mật ong & Đặc sản cao nguyên", Description = "Mật ong hoa cà phê, phấn hoa rừng, tinh bột nghệ" },
                new Category { CategoryId = 14, CategoryName = "Đậu hạt & Ngũ cốc dinh dưỡng", Description = "Hạt macca Lâm Đồng, đậu ngự Đà Lạt, hạt điều rang" },
                new Category { CategoryId = 15, CategoryName = "Gia vị tự nhiên & Sốt salad", Description = "Sốt mè rang hữu cơ, dầu ô liu, giấm táo tự nhiên" }
            );

            // 2. Nạp sẵn 15 khách hàng thân thiết vào bảng Customers (Số nhà, Đường, Phường, TP. HCM)
            modelBuilder.Entity<Customer>().HasData(
                new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn A", PhoneNumber = "0901122334", Address = "125 Lê Lợi, Phường Bến Thành, TP. HCM", MembershipRank = "Vàng", RewardPoints = 150 },
                new Customer { CustomerId = 2, CustomerName = "Trần Thị B", PhoneNumber = "0918877665", Address = "88 Võ Văn Tần, Phường Xuân Hòa, TP. HCM", MembershipRank = "Bạc", RewardPoints = 50 },
                new Customer { CustomerId = 3, CustomerName = "Lê Văn C", PhoneNumber = "0983344556", Address = "210 Quang Trung, Phường Gò Vấp, TP. HCM", MembershipRank = "Chuẩn", RewardPoints = 10 },
                new Customer { CustomerId = 4, CustomerName = "Phạm Hồng Nhung", PhoneNumber = "0988456789", Address = "45 Điện Biên Phủ, Phường Gia Định, TP. HCM", MembershipRank = "Bạch Kim", RewardPoints = 520 },
                new Customer { CustomerId = 5, CustomerName = "Võ Thành Nam", PhoneNumber = "0909567890", Address = "162 Phan Xích Long, Phường Cầu Kiệu, TP. HCM", MembershipRank = "Bạc", RewardPoints = 80 },
                new Customer { CustomerId = 6, CustomerName = "Đặng Minh Tuấn", PhoneNumber = "0932111222", Address = "74 Võ Văn Ngân, Phường Thủ Đức, TP. HCM", MembershipRank = "Vàng", RewardPoints = 210 },
                new Customer { CustomerId = 7, CustomerName = "Hoàng Thanh Thảo", PhoneNumber = "0945222333", Address = "19 Nguyễn Thị Thập, Phường Tân Mỹ, TP. HCM", MembershipRank = "Chuẩn", RewardPoints = 25 },
                new Customer { CustomerId = 8, CustomerName = "Bùi Quốc Bảo", PhoneNumber = "0977333444", Address = "312 Cộng Hòa, Phường Tân Bình, TP. HCM", MembershipRank = "Bạc", RewardPoints = 95 },
                new Customer { CustomerId = 9, CustomerName = "Ngô Thị Mai Hương", PhoneNumber = "0968444555", Address = "425 Đường 3 Tháng 2, Phường Diên Hồng, TP. HCM", MembershipRank = "Vàng", RewardPoints = 310 },
                new Customer { CustomerId = 10, CustomerName = "Dương Gia Huy", PhoneNumber = "0912555666", Address = "108 Nguyễn Trãi, Phường Chợ Quán, TP. HCM", MembershipRank = "Chuẩn", RewardPoints = 15 },
                new Customer { CustomerId = 11, CustomerName = "Lý Thu Trang", PhoneNumber = "0903666777", Address = "24 Nguyễn Ảnh Thủ, Phường Trung Mỹ Tây, TP. HCM", MembershipRank = "Bạch Kim", RewardPoints = 640 },
                new Customer { CustomerId = 12, CustomerName = "Trương Hoàng Phúc", PhoneNumber = "0938777888", Address = "278 Lũy Bán Bích, Phường Phú Thạnh, TP. HCM", MembershipRank = "Bạc", RewardPoints = 70 },
                new Customer { CustomerId = 13, CustomerName = "Hồ Ngọc Lan", PhoneNumber = "0989888999", Address = "514 Tên Lửa, Phường Bình Trị Đông, TP. HCM", MembershipRank = "Chuẩn", RewardPoints = 30 },
                new Customer { CustomerId = 14, CustomerName = "Đỗ Quang Vinh", PhoneNumber = "0907999000", Address = "63 Hoàng Diệu, Phường Xóm Chiếu, TP. HCM", MembershipRank = "Vàng", RewardPoints = 185 },
                new Customer { CustomerId = 15, CustomerName = "Mai Phương Thúy", PhoneNumber = "0919000111", Address = "184 Lạc Long Quân, Phường Hòa Bình, TP. HCM", MembershipRank = "Bạc", RewardPoints = 110 }
            );

            // 3. Nạp sẵn bộ 15 tài khoản phân quyền 3 vai trò Admin / Cashier / Warehouse vào bảng Users
            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, Username = "admin01", Password = "123456", FullName = "Nguyễn Quản Trị", Role = "Admin", IsActive = true },
                new User { Id = 2, Username = "admin02", Password = "123456", FullName = "Trần Giám Đốc", Role = "Admin", IsActive = true },
                new User { Id = 3, Username = "cashier01", Password = "123456", FullName = "Lê Thu Ngân", Role = "Cashier", IsActive = true },
                new User { Id = 4, Username = "cashier02", Password = "123456", FullName = "Phạm Bán Hàng", Role = "Cashier", IsActive = true },
                new User { Id = 5, Username = "cashier03", Password = "123456", FullName = "Hoàng Thu Ngân", Role = "Cashier", IsActive = true },
                new User { Id = 6, Username = "cashier04", Password = "123456", FullName = "Vũ Thị Quầy", Role = "Cashier", IsActive = true },
                new User { Id = 7, Username = "cashier05", Password = "123456", FullName = "Đỗ Bán Lẻ", Role = "Cashier", IsActive = true },
                new User { Id = 8, Username = "ware01", Password = "123456", FullName = "Ngô Quản Kho", Role = "Warehouse", IsActive = true },
                new User { Id = 9, Username = "ware02", Password = "123456", FullName = "Bùi Kiểm Kê", Role = "Warehouse", IsActive = true },
                new User { Id = 10, Username = "ware03", Password = "123456", FullName = "Dương Thủ Kho", Role = "Warehouse", IsActive = true },
                new User { Id = 11, Username = "ware04", Password = "123456", FullName = "Lý Nhập Hàng", Role = "Warehouse", IsActive = true },
                new User { Id = 12, Username = "admin_backup", Password = "123456", FullName = "Đặng Hỗ Trợ", Role = "Admin", IsActive = true },
                new User { Id = 13, Username = "cashier06", Password = "123456", FullName = "Hồ Ca Chiều", Role = "Cashier", IsActive = true },
                new User { Id = 14, Username = "ware05", Password = "123456", FullName = "Trương Vận Chuyển", Role = "Warehouse", IsActive = true },
                new User { Id = 15, Username = "supervisor", Password = "123456", FullName = "Mai Giám Sát", Role = "Admin", IsActive = true }
            );

            // 4. Nạp sẵn 15 sản phẩm rau sạch & nông sản Đà Lạt Farm chuẩn mã vạch EAN-13
            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, Barcode = "8938501000001", ProductName = "Xà lách thủy canh Lolo xanh Đà Lạt (300g)", Price = 28000m, StockQuantity = 120, CategoryId = 1 },
                new Product { ProductId = 2, Barcode = "8938501000002", ProductName = "Cà rốt tươi Đà Lạt chuẩn VietGAP (Túi 1kg)", Price = 32000m, StockQuantity = 150, CategoryId = 2 },
                new Product { ProductId = 3, Barcode = "8938501000003", ProductName = "Rau mùi tây & Hương thảo tươi (Vỉ 100g)", Price = 22000m, StockQuantity = 90, CategoryId = 3 },
                new Product { ProductId = 4, Barcode = "8938501000004", ProductName = "Nấm đùi gà tươi Đà Lạt Farm (Khay 300g)", Price = 45000m, StockQuantity = 85, CategoryId = 4 },
                new Product { ProductId = 5, Barcode = "8938501000005", ProductName = "Dâu tây giống Nhật Đà Lạt (Hộp 500g)", Price = 165000m, StockQuantity = 45, CategoryId = 5 },
                new Product { ProductId = 6, Barcode = "8938501000006", ProductName = "Cà chua bi thủy canh đỏ (Hộp 500g)", Price = 38000m, StockQuantity = 110, CategoryId = 6 },
                new Product { ProductId = 7, Barcode = "8938501000007", ProductName = "Ớt chuông Đà Lạt 3 màu (Combo 500g)", Price = 48000m, StockQuantity = 75, CategoryId = 7 },
                new Product { ProductId = 8, Barcode = "8938501000008", ProductName = "Khoai lang mật Tà Nung Đà Lạt (Túi 2kg)", Price = 65000m, StockQuantity = 95, CategoryId = 8 },
                new Product { ProductId = 9, Barcode = "8938501000009", ProductName = "Bông Atiso tươi Đà Lạt loại 1 (Túi 1kg)", Price = 120000m, StockQuantity = 50, CategoryId = 9 },
                new Product { ProductId = 10, Barcode = "8938501000010", ProductName = "Hồng treo gió công nghệ Nhật (Hộp 500g)", Price = 195000m, StockQuantity = 40, CategoryId = 10 },
                new Product { ProductId = 11, Barcode = "8938501000011", ProductName = "Nước cốt dâu tằm Đà Lạt nguyên chất (500ml)", Price = 85000m, StockQuantity = 60, CategoryId = 11 },
                new Product { ProductId = 12, Barcode = "8938501000012", ProductName = "Sữa tươi thanh trùng Đà Lạt Milk (950ml)", Price = 42000m, StockQuantity = 80, CategoryId = 12 },
                new Product { ProductId = 13, Barcode = "8938501000013", ProductName = "Mật ong hoa cà phê Lâm Đồng (Chai 500ml)", Price = 145000m, StockQuantity = 55, CategoryId = 13 },
                new Product { ProductId = 14, Barcode = "8938501000014", ProductName = "Hạt Macca nứt vỏ Lâm Đồng (Hộp 500g)", Price = 175000m, StockQuantity = 35, CategoryId = 14 },
                new Product { ProductId = 15, Barcode = "8938501000015", ProductName = "Sốt mè rang trộn salad hữu cơ (Chai 250ml)", Price = 55000m, StockQuantity = 100, CategoryId = 15 }
            );

            // 5. Nạp sẵn 15 hóa đơn mẫu vào Orders & 15 dòng chi tiết vào OrderDetails (đồng bộ 15 dòng toàn bộ 6 bảng)
            modelBuilder.Entity<Order>().HasData(
                new Order { OrderId = 1, OrderDate = new DateTime(2026, 12, 19, 8, 15, 0), CashierUsername = "cashier01", CustomerId = 1, TotalAmount = 56000m },
                new Order { OrderId = 2, OrderDate = new DateTime(2026, 12, 19, 8, 40, 0), CashierUsername = "cashier02", CustomerId = 2, TotalAmount = 96000m },
                new Order { OrderId = 3, OrderDate = new DateTime(2026, 12, 19, 9, 5, 0), CashierUsername = "cashier03", CustomerId = 3, TotalAmount = 44000m },
                new Order { OrderId = 4, OrderDate = new DateTime(2026, 12, 19, 9, 30, 0), CashierUsername = "cashier01", CustomerId = 4, TotalAmount = 90000m },
                new Order { OrderId = 5, OrderDate = new DateTime(2026, 12, 19, 10, 0, 0), CashierUsername = "cashier04", CustomerId = 5, TotalAmount = 165000m },
                new Order { OrderId = 6, OrderDate = new DateTime(2026, 12, 19, 10, 25, 0), CashierUsername = "cashier02", CustomerId = 6, TotalAmount = 76000m },
                new Order { OrderId = 7, OrderDate = new DateTime(2026, 12, 19, 10, 50, 0), CashierUsername = "cashier05", CustomerId = 7, TotalAmount = 96000m },
                new Order { OrderId = 8, OrderDate = new DateTime(2026, 12, 19, 11, 15, 0), CashierUsername = "cashier03", CustomerId = 8, TotalAmount = 65000m },
                new Order { OrderId = 9, OrderDate = new DateTime(2026, 12, 19, 11, 45, 0), CashierUsername = "cashier06", CustomerId = 9, TotalAmount = 120000m },
                new Order { OrderId = 10, OrderDate = new DateTime(2026, 12, 19, 12, 30, 0), CashierUsername = "cashier01", CustomerId = 10, TotalAmount = 195000m },
                new Order { OrderId = 11, OrderDate = new DateTime(2026, 12, 19, 13, 10, 0), CashierUsername = "cashier04", CustomerId = 11, TotalAmount = 170000m },
                new Order { OrderId = 12, OrderDate = new DateTime(2026, 12, 19, 13, 45, 0), CashierUsername = "cashier02", CustomerId = 12, TotalAmount = 126000m },
                new Order { OrderId = 13, OrderDate = new DateTime(2026, 12, 19, 14, 20, 0), CashierUsername = "cashier05", CustomerId = 13, TotalAmount = 145000m },
                new Order { OrderId = 14, OrderDate = new DateTime(2026, 12, 19, 14, 55, 0), CashierUsername = "cashier06", CustomerId = 14, TotalAmount = 175000m },
                new Order { OrderId = 15, OrderDate = new DateTime(2026, 12, 19, 15, 30, 0), CashierUsername = "cashier03", CustomerId = 15, TotalAmount = 110000m }
            );

            modelBuilder.Entity<OrderDetail>().HasData(
                new OrderDetail { OrderDetailId = 1, OrderId = 1, ProductId = 1, Quantity = 2, UnitPrice = 28000m },
                new OrderDetail { OrderDetailId = 2, OrderId = 2, ProductId = 2, Quantity = 3, UnitPrice = 32000m },
                new OrderDetail { OrderDetailId = 3, OrderId = 3, ProductId = 3, Quantity = 2, UnitPrice = 22000m },
                new OrderDetail { OrderDetailId = 4, OrderId = 4, ProductId = 4, Quantity = 2, UnitPrice = 45000m },
                new OrderDetail { OrderDetailId = 5, OrderId = 5, ProductId = 5, Quantity = 1, UnitPrice = 165000m },
                new OrderDetail { OrderDetailId = 6, OrderId = 6, ProductId = 6, Quantity = 2, UnitPrice = 38000m },
                new OrderDetail { OrderDetailId = 7, OrderId = 7, ProductId = 7, Quantity = 2, UnitPrice = 48000m },
                new OrderDetail { OrderDetailId = 8, OrderId = 8, ProductId = 8, Quantity = 1, UnitPrice = 65000m },
                new OrderDetail { OrderDetailId = 9, OrderId = 9, ProductId = 9, Quantity = 1, UnitPrice = 120000m },
                new OrderDetail { OrderDetailId = 10, OrderId = 10, ProductId = 10, Quantity = 1, UnitPrice = 195000m },
                new OrderDetail { OrderDetailId = 11, OrderId = 11, ProductId = 11, Quantity = 2, UnitPrice = 85000m },
                new OrderDetail { OrderDetailId = 12, OrderId = 12, ProductId = 12, Quantity = 3, UnitPrice = 42000m },
                new OrderDetail { OrderDetailId = 13, OrderId = 13, ProductId = 13, Quantity = 1, UnitPrice = 145000m },
                new OrderDetail { OrderDetailId = 14, OrderId = 14, ProductId = 14, Quantity = 1, UnitPrice = 175000m },
                new OrderDetail { OrderDetailId = 15, OrderId = 15, ProductId = 15, Quantity = 2, UnitPrice = 55000m }
            );
        }
    }
}
