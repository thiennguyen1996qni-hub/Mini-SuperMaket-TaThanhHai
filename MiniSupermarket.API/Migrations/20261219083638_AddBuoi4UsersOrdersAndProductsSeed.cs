using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class AddBuoi4UsersOrdersAndProductsSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CashierUsername = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: true),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.OrderId);
                    table.ForeignKey(
                        name: "FK_Orders_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId");
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OrderDetails",
                columns: table => new
                {
                    OrderDetailId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderDetails", x => x.OrderDetailId);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description" },
                values: new object[,]
                {
                    { 6, "Lương thực & Gạo ngũ cốc", "Gạo thơm ST25, yến mạch, đậu các loại" },
                    { 7, "Thực phẩm đông lạnh", "Xúc xích, cá viên, há cảo, kem lạnh" },
                    { 8, "Đồ hộp & Thực phẩm chế biến", "Cá hộp, thịt hộp, pate, dưa muối" },
                    { 9, "Cà phê & Đồ uống pha chế", "Cà phê hòa tan, ca cao, trà túi lọc" },
                    { 10, "Chăm sóc cá nhân", "Dầu gội, sữa tắm, kem đánh răng" },
                    { 11, "Hóa mỹ phẩm & Giặt tẩy", "Nước giặt, nước rửa chén, nước lau sàn" },
                    { 12, "Đồ dùng gia đình & Nhà bếp", "Khăn giấy, màng bọc thực phẩm, túi rác" },
                    { 13, "Chăm sóc mẹ & Bé", "Sữa bột trẻ em, tã bỉm, khăn ướt" },
                    { 14, "Trái cây & Rau củ tươi", "Trái cây theo mùa, rau sạch VietGAP" },
                    { 15, "Văn phòng phẩm tiện ích", "Pin tiểu, bút viết, sổ tay, băng keo" }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { 4, "Quận Bình Thạnh, TP. HCM", "Phạm Hồng Nhung", "Bạch Kim", "0988456789", 520 },
                    { 5, "Quận Phú Nhuận, TP. HCM", "Võ Thành Nam", "Bạc", "0909567890", 80 },
                    { 6, "TP. Thủ Đức, TP. HCM", "Đặng Minh Tuấn", "Vàng", "0932111222", 210 },
                    { 7, "Quận 7, TP. HCM", "Hoàng Thanh Thảo", "Chuẩn", "0945222333", 25 },
                    { 8, "Quận Tân Bình, TP. HCM", "Bùi Quốc Bảo", "Bạc", "0977333444", 95 },
                    { 9, "Quận 10, TP. HCM", "Ngô Thị Mai Hương", "Vàng", "0968444555", 310 },
                    { 10, "Quận 5, TP. HCM", "Dương Gia Huy", "Chuẩn", "0912555666", 15 },
                    { 11, "Quận 12, TP. HCM", "Lý Thu Trang", "Bạch Kim", "0903666777", 640 },
                    { 12, "Quận Tân Phú, TP. HCM", "Trương Hoàng Phúc", "Bạc", "0938777888", 70 },
                    { 13, "Quận Bình Tân, TP. HCM", "Hồ Ngọc Lan", "Chuẩn", "0989888999", 30 },
                    { 14, "Quận 4, TP. HCM", "Đỗ Quang Vinh", "Vàng", "0907999000", 185 },
                    { 15, "Quận 2, TP. Thủ Đức", "Mai Phương Thúy", "Bạc", "0919000111", 110 }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CashierUsername", "CustomerId", "OrderDate", "TotalAmount" },
                values: new object[] { 1, "cashier01", 1, new DateTime(2026, 12, 19, 9, 15, 0, 0, DateTimeKind.Unspecified), 222000m });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "Price", "ProductName", "StockQuantity" },
                values: new object[,]
                {
                    { 1, "8938501000001", 1, 18500m, "Bánh quy Oreo Socola 133g", 120 },
                    { 2, "8938501000002", 2, 10000m, "Nước ngọt Coca-Cola Lon 330ml", 240 },
                    { 3, "8938501000003", 3, 34000m, "Sữa tươi tiệt trùng Vinamilk 100% 1L", 90 },
                    { 4, "8938501000004", 4, 118000m, "Thùng 30 gói Mì Hảo Hảo Tôm Chua Cay", 65 },
                    { 5, "8938501000005", 5, 42000m, "Nước mắm Nam Ngư Đệ Nhị Chai 750ml", 75 }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "FullName", "IsActive", "Password", "Role", "Username" },
                values: new object[,]
                {
                    { 1, "Nguyễn Quản Trị", true, "123456", "Admin", "admin01" },
                    { 2, "Trần Giám Đốc", true, "123456", "Admin", "admin02" },
                    { 3, "Lê Thu Ngân", true, "123456", "Cashier", "cashier01" },
                    { 4, "Phạm Bán Hàng", true, "123456", "Cashier", "cashier02" },
                    { 5, "Hoàng Thu Ngân", true, "123456", "Cashier", "cashier03" },
                    { 6, "Vũ Thị Quầy", true, "123456", "Cashier", "cashier04" },
                    { 7, "Đỗ Bán Lẻ", true, "123456", "Cashier", "cashier05" },
                    { 8, "Ngô Quản Kho", true, "123456", "Warehouse", "ware01" },
                    { 9, "Bùi Kiểm Kê", true, "123456", "Warehouse", "ware02" },
                    { 10, "Dương Thủ Kho", true, "123456", "Warehouse", "ware03" },
                    { 11, "Lý Nhập Hàng", true, "123456", "Warehouse", "ware04" },
                    { 12, "Đặng Hỗ Trợ", true, "123456", "Admin", "admin_backup" },
                    { 13, "Hồ Ca Chiều", true, "123456", "Cashier", "cashier06" },
                    { 14, "Trương Vận Chuyển", true, "123456", "Warehouse", "ware05" },
                    { 15, "Mai Giám Sát", true, "123456", "Admin", "supervisor" }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[] { 1, 1, 1, 2, 18500m });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CashierUsername", "CustomerId", "OrderDate", "TotalAmount" },
                values: new object[,]
                {
                    { 2, "cashier02", 4, new DateTime(2026, 12, 19, 10, 30, 0, 0, DateTimeKind.Unspecified), 384000m },
                    { 3, "cashier01", 6, new DateTime(2026, 12, 19, 13, 45, 0, 0, DateTimeKind.Unspecified), 136000m }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "Price", "ProductName", "StockQuantity" },
                values: new object[,]
                {
                    { 6, "8938501000006", 6, 185000m, "Gạo thơm đặc sản ST25 Ông Cua Túi 5kg", 40 },
                    { 7, "8938501000007", 7, 54000m, "Xúc xích tiệt trùng Vissan Dinh dưỡng 500g", 55 },
                    { 8, "8938501000008", 8, 32000m, "Cá ngừ ngâm dầu Hạ Long Hộp 175g", 80 },
                    { 9, "8938501000009", 9, 68000m, "Cà phê hòa tan Trung Nguyên G7 (Hộp 21 gói)", 95 },
                    { 10, "8938501000010", 10, 169000m, "Dầu gội Clear Mát Lạnh Bạc Hà Chai 630g", 45 },
                    { 11, "8938501000011", 11, 215000m, "Nước giặt OMO Matic Cửa Trước Túi 3.6kg", 38 },
                    { 12, "8938501000012", 12, 79000m, "Lốc 10 cuộn Khăn giấy lụa Puri Cao cấp", 60 },
                    { 13, "8938501000013", 13, 265000m, "Tã quần Bobby Siêu Thấm Size L (Gói 54 miếng)", 30 },
                    { 14, "8938501000014", 14, 135000m, "Táo Envy New Zealand Nhập khẩu (Hộp 1kg)", 25 },
                    { 15, "8938501000015", 15, 58000m, "Vỉ 4 viên Pin Kiềm Energizer Max AA", 100 }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 2, 1, 6, 1, 185000m },
                    { 3, 2, 10, 1, 169000m },
                    { 4, 2, 11, 1, 215000m },
                    { 5, 3, 9, 2, 68000m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_OrderId",
                table: "OrderDetails",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_ProductId",
                table: "OrderDetails",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerId",
                table: "Orders",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderDetails");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 15);
        }
    }
}
