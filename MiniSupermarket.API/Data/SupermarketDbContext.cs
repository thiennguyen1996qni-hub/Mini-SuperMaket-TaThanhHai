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

            // 1. Nạp sẵn 15 danh mục nhóm hàng siêu thị vào bảng Categories
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Bánh kẹo & Đồ ăn vặt", Description = "Snack, bánh quy, kẹo dẻo các loại" },
                new Category { CategoryId = 2, CategoryName = "Nước giải khát & Trà", Description = "Nước ngọt có gas, nước khoáng, trà đóng chai" },
                new Category { CategoryId = 3, CategoryName = "Sữa & Sản phẩm từ sữa", Description = "Sữa tươi, sữa chua, phô mai dinh dưỡng" },
                new Category { CategoryId = 4, CategoryName = "Mì gói & Thực phẩm ăn liền", Description = "Mì ăn liền, phở khô, cháo gói tiện lợi" },
                new Category { CategoryId = 5, CategoryName = "Gia vị & Dầu ăn", Description = "Nước mắm, hạt nêm, dầu thực vật, nước tương" },
                new Category { CategoryId = 6, CategoryName = "Lương thực & Gạo ngũ cốc", Description = "Gạo thơm ST25, yến mạch, đậu các loại" },
                new Category { CategoryId = 7, CategoryName = "Thực phẩm đông lạnh", Description = "Xúc xích, cá viên, há cảo, kem lạnh" },
                new Category { CategoryId = 8, CategoryName = "Đồ hộp & Thực phẩm chế biến", Description = "Cá hộp, thịt hộp, pate, dưa muối" },
                new Category { CategoryId = 9, CategoryName = "Cà phê & Đồ uống pha chế", Description = "Cà phê hòa tan, ca cao, trà túi lọc" },
                new Category { CategoryId = 10, CategoryName = "Chăm sóc cá nhân", Description = "Dầu gội, sữa tắm, kem đánh răng" },
                new Category { CategoryId = 11, CategoryName = "Hóa mỹ phẩm & Giặt tẩy", Description = "Nước giặt, nước rửa chén, nước lau sàn" },
                new Category { CategoryId = 12, CategoryName = "Đồ dùng gia đình & Nhà bếp", Description = "Khăn giấy, màng bọc thực phẩm, túi rác" },
                new Category { CategoryId = 13, CategoryName = "Chăm sóc mẹ & Bé", Description = "Sữa bột trẻ em, tã bỉm, khăn ướt" },
                new Category { CategoryId = 14, CategoryName = "Trái cây & Rau củ tươi", Description = "Trái cây theo mùa, rau sạch VietGAP" },
                new Category { CategoryId = 15, CategoryName = "Văn phòng phẩm tiện ích", Description = "Pin tiểu, bút viết, sổ tay, băng keo" }
            );

            // 2. Nạp sẵn 15 khách hàng thân thiết vào bảng Customers (có địa chỉ số nhà, đường, phường, quận cụ thể)
            modelBuilder.Entity<Customer>().HasData(
                new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn A", PhoneNumber = "0901122334", Address = "125 Lê Lợi, P. Bến Thành, Quận 1, TP. HCM", MembershipRank = "Vàng", RewardPoints = 150 },
                new Customer { CustomerId = 2, CustomerName = "Trần Thị B", PhoneNumber = "0918877665", Address = "88 Võ Văn Tần, P. 6, Quận 3, TP. HCM", MembershipRank = "Bạc", RewardPoints = 50 },
                new Customer { CustomerId = 3, CustomerName = "Lê Văn C", PhoneNumber = "0983344556", Address = "210 Quang Trung, P. 10, Quận Gò Vấp, TP. HCM", MembershipRank = "Chuẩn", RewardPoints = 10 },
                new Customer { CustomerId = 4, CustomerName = "Phạm Hồng Nhung", PhoneNumber = "0988456789", Address = "45 Điện Biên Phủ, P. 15, Quận Bình Thạnh, TP. HCM", MembershipRank = "Bạch Kim", RewardPoints = 520 },
                new Customer { CustomerId = 5, CustomerName = "Võ Thành Nam", PhoneNumber = "0909567890", Address = "162 Phan Xích Long, P. 2, Quận Phú Nhuận, TP. HCM", MembershipRank = "Bạc", RewardPoints = 80 },
                new Customer { CustomerId = 6, CustomerName = "Đặng Minh Tuấn", PhoneNumber = "0932111222", Address = "74 Võ Văn Ngân, P. Bình Thọ, TP. Thủ Đức, TP. HCM", MembershipRank = "Vàng", RewardPoints = 210 },
                new Customer { CustomerId = 7, CustomerName = "Hoàng Thanh Thảo", PhoneNumber = "0945222333", Address = "19 Nguyễn Thị Thập, P. Tân Phú, Quận 7, TP. HCM", MembershipRank = "Chuẩn", RewardPoints = 25 },
                new Customer { CustomerId = 8, CustomerName = "Bùi Quốc Bảo", PhoneNumber = "0977333444", Address = "312 Cộng Hòa, P. 13, Quận Tân Bình, TP. HCM", MembershipRank = "Bạc", RewardPoints = 95 },
                new Customer { CustomerId = 9, CustomerName = "Ngô Thị Mai Hương", PhoneNumber = "0968444555", Address = "425 Đường 3 Tháng 2, P. 12, Quận 10, TP. HCM", MembershipRank = "Vàng", RewardPoints = 310 },
                new Customer { CustomerId = 10, CustomerName = "Dương Gia Huy", PhoneNumber = "0912555666", Address = "108 Nguyễn Trãi, P. 3, Quận 5, TP. HCM", MembershipRank = "Chuẩn", RewardPoints = 15 },
                new Customer { CustomerId = 11, CustomerName = "Lý Thu Trang", PhoneNumber = "0903666777", Address = "24 Nguyễn Ảnh Thủ, P. Trung Mỹ Tây, Quận 12, TP. HCM", MembershipRank = "Bạch Kim", RewardPoints = 640 },
                new Customer { CustomerId = 12, CustomerName = "Trương Hoàng Phúc", PhoneNumber = "0938777888", Address = "278 Lũy Bán Bích, P. Hòa Thạnh, Quận Tân Phú, TP. HCM", MembershipRank = "Bạc", RewardPoints = 70 },
                new Customer { CustomerId = 13, CustomerName = "Hồ Ngọc Lan", PhoneNumber = "0989888999", Address = "514 Tên Lửa, P. Bình Trị Đông B, Quận Bình Tân, TP. HCM", MembershipRank = "Chuẩn", RewardPoints = 30 },
                new Customer { CustomerId = 14, CustomerName = "Đỗ Quang Vinh", PhoneNumber = "0907999000", Address = "63 Hoàng Diệu, P. 13, Quận 4, TP. HCM", MembershipRank = "Vàng", RewardPoints = 185 },
                new Customer { CustomerId = 15, CustomerName = "Mai Phương Thúy", PhoneNumber = "0919000111", Address = "184 Lạc Long Quân, P. 3, Quận 11, TP. HCM", MembershipRank = "Bạc", RewardPoints = 110 }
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

            // 4. Nạp sẵn 15 sản phẩm mẫu chuẩn mã vạch EAN-13 phân bổ trên 15 nhóm hàng (giống chuẩn 15 dòng)
            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, Barcode = "8938501000001", ProductName = "Bánh quy Oreo Socola 133g", Price = 18500m, StockQuantity = 120, CategoryId = 1 },
                new Product { ProductId = 2, Barcode = "8938501000002", ProductName = "Nước ngọt Coca-Cola Lon 330ml", Price = 10000m, StockQuantity = 240, CategoryId = 2 },
                new Product { ProductId = 3, Barcode = "8938501000003", ProductName = "Sữa tươi tiệt trùng Vinamilk 100% 1L", Price = 34000m, StockQuantity = 90, CategoryId = 3 },
                new Product { ProductId = 4, Barcode = "8938501000004", ProductName = "Thùng 30 gói Mì Hảo Hảo Tôm Chua Cay", Price = 118000m, StockQuantity = 65, CategoryId = 4 },
                new Product { ProductId = 5, Barcode = "8938501000005", ProductName = "Nước mắm Nam Ngư Đệ Nhị Chai 750ml", Price = 42000m, StockQuantity = 75, CategoryId = 5 },
                new Product { ProductId = 6, Barcode = "8938501000006", ProductName = "Gạo thơm đặc sản ST25 Ông Cua Túi 5kg", Price = 185000m, StockQuantity = 40, CategoryId = 6 },
                new Product { ProductId = 7, Barcode = "8938501000007", ProductName = "Xúc xích tiệt trùng Vissan Dinh dưỡng 500g", Price = 54000m, StockQuantity = 55, CategoryId = 7 },
                new Product { ProductId = 8, Barcode = "8938501000008", ProductName = "Cá ngừ ngâm dầu Hạ Long Hộp 175g", Price = 32000m, StockQuantity = 80, CategoryId = 8 },
                new Product { ProductId = 9, Barcode = "8938501000009", ProductName = "Cà phê hòa tan Trung Nguyên G7 (Hộp 21 gói)", Price = 68000m, StockQuantity = 95, CategoryId = 9 },
                new Product { ProductId = 10, Barcode = "8938501000010", ProductName = "Dầu gội Clear Mát Lạnh Bạc Hà Chai 630g", Price = 169000m, StockQuantity = 45, CategoryId = 10 },
                new Product { ProductId = 11, Barcode = "8938501000011", ProductName = "Nước giặt OMO Matic Cửa Trước Túi 3.6kg", Price = 215000m, StockQuantity = 38, CategoryId = 11 },
                new Product { ProductId = 12, Barcode = "8938501000012", ProductName = "Lốc 10 cuộn Khăn giấy lụa Puri Cao cấp", Price = 79000m, StockQuantity = 60, CategoryId = 12 },
                new Product { ProductId = 13, Barcode = "8938501000013", ProductName = "Tã quần Bobby Siêu Thấm Size L (Gói 54 miếng)", Price = 265000m, StockQuantity = 30, CategoryId = 13 },
                new Product { ProductId = 14, Barcode = "8938501000014", ProductName = "Táo Envy New Zealand Nhập khẩu (Hộp 1kg)", Price = 135000m, StockQuantity = 25, CategoryId = 14 },
                new Product { ProductId = 15, Barcode = "8938501000015", ProductName = "Vỉ 4 viên Pin Kiềm Energizer Max AA", Price = 58000m, StockQuantity = 100, CategoryId = 15 }
            );

            // 5. Nạp sẵn hóa đơn mẫu vào Orders & OrderDetails
            modelBuilder.Entity<Order>().HasData(
                new Order { OrderId = 1, OrderDate = new DateTime(2026, 12, 19, 9, 15, 0), CashierUsername = "cashier01", CustomerId = 1, TotalAmount = 222000m },
                new Order { OrderId = 2, OrderDate = new DateTime(2026, 12, 19, 10, 30, 0), CashierUsername = "cashier02", CustomerId = 4, TotalAmount = 384000m },
                new Order { OrderId = 3, OrderDate = new DateTime(2026, 12, 19, 13, 45, 0), CashierUsername = "cashier01", CustomerId = 6, TotalAmount = 136000m }
            );

            modelBuilder.Entity<OrderDetail>().HasData(
                new OrderDetail { OrderDetailId = 1, OrderId = 1, ProductId = 1, Quantity = 2, UnitPrice = 18500m },
                new OrderDetail { OrderDetailId = 2, OrderId = 1, ProductId = 6, Quantity = 1, UnitPrice = 185000m },
                new OrderDetail { OrderDetailId = 3, OrderId = 2, ProductId = 10, Quantity = 1, UnitPrice = 169000m },
                new OrderDetail { OrderDetailId = 4, OrderId = 2, ProductId = 11, Quantity = 1, UnitPrice = 215000m },
                new OrderDetail { OrderDetailId = 5, OrderId = 3, ProductId = 9, Quantity = 2, UnitPrice = 68000m }
            );
        }
    }
}
