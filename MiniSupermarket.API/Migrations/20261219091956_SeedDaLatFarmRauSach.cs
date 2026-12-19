using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class SeedDaLatFarmRauSach : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 1,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Rau ăn lá hữu cơ Đà Lạt", "Xà lách thủy canh, cải bó xôi, cải ngọt chuẩn VietGAP" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 2,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Củ quả tươi Đà Lạt", "Cà rốt, khoai tây hồng, củ dền đỏ, su hào tươi" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 3,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Rau gia vị & Thảo mộc", "Hương thảo, mùi tây, ngò rí, hành lá, húng quế" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 4,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Nấm tươi các loại", "Nấm đùi gà, nấm kim châm, nấm bào ngư trắng Đà Lạt" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 5,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Trái cây đặc sản Đà Lạt", "Dâu tây giống Nhật, bơ sáp 034, hồng giòn cao nguyên" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 6,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Cà chua & Dưa leo thủy canh", "Cà chua bi đỏ, cà chua beef, dưa leo baby giòn ngọt" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 7,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Ớt chuông & Rau màu cao cấp", "Ớt chuông 3 màu, bông cải xanh, bông cải trắng" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 8,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Khoai lang & Nông sản củ", "Khoai lang mật Tà Nung, khoai môn sáp Lâm Đồng" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 9,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Hoa Atiso & Trà thảo dược", "Bông atiso tươi loại 1, trà atiso túi lọc, trà hoa cúc" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 10,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Mứt & Trái cây sấy Đà Lạt", "Hồng treo gió, dâu tây sấy dẻo, khoai lang sấy giòn" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 11,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Nước ép & Sinh tố nguyên chất", "Nước cốt dâu tằm, nước ép chanh dây, siro atiso" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 12,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Sữa tươi & Sữa hạt nông trại", "Sữa tươi thanh trùng Đà Lạt Milk, sữa đậu nành, sữa bắp" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 13,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Mật ong & Đặc sản cao nguyên", "Mật ong hoa cà phê, phấn hoa rừng, tinh bột nghệ" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 14,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Đậu hạt & Ngũ cốc dinh dưỡng", "Hạt macca Lâm Đồng, đậu ngự Đà Lạt, hạt điều rang" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 15,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Gia vị tự nhiên & Sốt salad", "Sốt mè rang hữu cơ, dầu ô liu, giấm táo tự nhiên" });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 1,
                column: "UnitPrice",
                value: 28000m);

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 2,
                columns: new[] { "Quantity", "UnitPrice" },
                values: new object[] { 3, 32000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 3,
                columns: new[] { "Quantity", "UnitPrice" },
                values: new object[] { 2, 22000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 4,
                columns: new[] { "Quantity", "UnitPrice" },
                values: new object[] { 2, 45000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 5,
                columns: new[] { "Quantity", "UnitPrice" },
                values: new object[] { 1, 165000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 6,
                columns: new[] { "Quantity", "UnitPrice" },
                values: new object[] { 2, 38000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 7,
                column: "UnitPrice",
                value: 48000m);

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 8,
                columns: new[] { "Quantity", "UnitPrice" },
                values: new object[] { 1, 65000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 9,
                columns: new[] { "Quantity", "UnitPrice" },
                values: new object[] { 1, 120000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 10,
                column: "UnitPrice",
                value: 195000m);

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 11,
                columns: new[] { "Quantity", "UnitPrice" },
                values: new object[] { 2, 85000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 12,
                columns: new[] { "Quantity", "UnitPrice" },
                values: new object[] { 3, 42000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 13,
                column: "UnitPrice",
                value: 145000m);

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 14,
                columns: new[] { "Quantity", "UnitPrice" },
                values: new object[] { 1, 175000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 15,
                columns: new[] { "Quantity", "UnitPrice" },
                values: new object[] { 2, 55000m });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 1,
                column: "TotalAmount",
                value: 56000m);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 2,
                column: "TotalAmount",
                value: 96000m);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 3,
                column: "TotalAmount",
                value: 44000m);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 4,
                column: "TotalAmount",
                value: 90000m);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 5,
                column: "TotalAmount",
                value: 165000m);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 6,
                column: "TotalAmount",
                value: 76000m);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 7,
                column: "TotalAmount",
                value: 96000m);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 8,
                column: "TotalAmount",
                value: 65000m);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 9,
                column: "TotalAmount",
                value: 120000m);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 10,
                column: "TotalAmount",
                value: 195000m);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 11,
                column: "TotalAmount",
                value: 170000m);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 12,
                column: "TotalAmount",
                value: 126000m);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 13,
                column: "TotalAmount",
                value: 145000m);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 14,
                column: "TotalAmount",
                value: 175000m);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 15,
                column: "TotalAmount",
                value: 110000m);

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 1,
                columns: new[] { "Price", "ProductName" },
                values: new object[] { 28000m, "Xà lách thủy canh Lolo xanh Đà Lạt (300g)" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 2,
                columns: new[] { "Price", "ProductName", "StockQuantity" },
                values: new object[] { 32000m, "Cà rốt tươi Đà Lạt chuẩn VietGAP (Túi 1kg)", 150 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 3,
                columns: new[] { "Price", "ProductName" },
                values: new object[] { 22000m, "Rau mùi tây & Hương thảo tươi (Vỉ 100g)" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 4,
                columns: new[] { "Price", "ProductName", "StockQuantity" },
                values: new object[] { 45000m, "Nấm đùi gà tươi Đà Lạt Farm (Khay 300g)", 85 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 5,
                columns: new[] { "Price", "ProductName", "StockQuantity" },
                values: new object[] { 165000m, "Dâu tây giống Nhật Đà Lạt (Hộp 500g)", 45 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 6,
                columns: new[] { "Price", "ProductName", "StockQuantity" },
                values: new object[] { 38000m, "Cà chua bi thủy canh đỏ (Hộp 500g)", 110 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 7,
                columns: new[] { "Price", "ProductName", "StockQuantity" },
                values: new object[] { 48000m, "Ớt chuông Đà Lạt 3 màu (Combo 500g)", 75 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 8,
                columns: new[] { "Price", "ProductName", "StockQuantity" },
                values: new object[] { 65000m, "Khoai lang mật Tà Nung Đà Lạt (Túi 2kg)", 95 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 9,
                columns: new[] { "Price", "ProductName", "StockQuantity" },
                values: new object[] { 120000m, "Bông Atiso tươi Đà Lạt loại 1 (Túi 1kg)", 50 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 10,
                columns: new[] { "Price", "ProductName", "StockQuantity" },
                values: new object[] { 195000m, "Hồng treo gió công nghệ Nhật (Hộp 500g)", 40 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 11,
                columns: new[] { "Price", "ProductName", "StockQuantity" },
                values: new object[] { 85000m, "Nước cốt dâu tằm Đà Lạt nguyên chất (500ml)", 60 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 12,
                columns: new[] { "Price", "ProductName", "StockQuantity" },
                values: new object[] { 42000m, "Sữa tươi thanh trùng Đà Lạt Milk (950ml)", 80 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 13,
                columns: new[] { "Price", "ProductName", "StockQuantity" },
                values: new object[] { 145000m, "Mật ong hoa cà phê Lâm Đồng (Chai 500ml)", 55 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 14,
                columns: new[] { "Price", "ProductName", "StockQuantity" },
                values: new object[] { 175000m, "Hạt Macca nứt vỏ Lâm Đồng (Hộp 500g)", 35 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 15,
                columns: new[] { "Price", "ProductName" },
                values: new object[] { 55000m, "Sốt mè rang trộn salad hữu cơ (Chai 250ml)" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 1,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Bánh kẹo & Đồ ăn vặt", "Snack, bánh quy, kẹo dẻo các loại" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 2,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Nước giải khát & Trà", "Nước ngọt có gas, nước khoáng, trà đóng chai" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 3,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Sữa & Sản phẩm từ sữa", "Sữa tươi, sữa chua, phô mai dinh dưỡng" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 4,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Mì gói & Thực phẩm ăn liền", "Mì ăn liền, phở khô, cháo gói tiện lợi" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 5,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Gia vị & Dầu ăn", "Nước mắm, hạt nêm, dầu thực vật, nước tương" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 6,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Lương thực & Gạo ngũ cốc", "Gạo thơm ST25, yến mạch, đậu các loại" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 7,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Thực phẩm đông lạnh", "Xúc xích, cá viên, há cảo, kem lạnh" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 8,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Đồ hộp & Thực phẩm chế biến", "Cá hộp, thịt hộp, pate, dưa muối" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 9,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Cà phê & Đồ uống pha chế", "Cà phê hòa tan, ca cao, trà túi lọc" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 10,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Chăm sóc cá nhân", "Dầu gội, sữa tắm, kem đánh răng" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 11,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Hóa mỹ phẩm & Giặt tẩy", "Nước giặt, nước rửa chén, nước lau sàn" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 12,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Đồ dùng gia đình & Nhà bếp", "Khăn giấy, màng bọc thực phẩm, túi rác" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 13,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Chăm sóc mẹ & Bé", "Sữa bột trẻ em, tã bỉm, khăn ướt" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 14,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Trái cây & Rau củ tươi", "Trái cây theo mùa, rau sạch VietGAP" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 15,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Văn phòng phẩm tiện ích", "Pin tiểu, bút viết, sổ tay, băng keo" });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 1,
                column: "UnitPrice",
                value: 18500m);

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 2,
                columns: new[] { "Quantity", "UnitPrice" },
                values: new object[] { 5, 10000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 3,
                columns: new[] { "Quantity", "UnitPrice" },
                values: new object[] { 3, 34000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 4,
                columns: new[] { "Quantity", "UnitPrice" },
                values: new object[] { 1, 118000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 5,
                columns: new[] { "Quantity", "UnitPrice" },
                values: new object[] { 2, 42000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 6,
                columns: new[] { "Quantity", "UnitPrice" },
                values: new object[] { 1, 185000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 7,
                column: "UnitPrice",
                value: 54000m);

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 8,
                columns: new[] { "Quantity", "UnitPrice" },
                values: new object[] { 3, 32000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 9,
                columns: new[] { "Quantity", "UnitPrice" },
                values: new object[] { 2, 68000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 10,
                column: "UnitPrice",
                value: 169000m);

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 11,
                columns: new[] { "Quantity", "UnitPrice" },
                values: new object[] { 1, 215000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 12,
                columns: new[] { "Quantity", "UnitPrice" },
                values: new object[] { 2, 79000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 13,
                column: "UnitPrice",
                value: 265000m);

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 14,
                columns: new[] { "Quantity", "UnitPrice" },
                values: new object[] { 2, 135000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 15,
                columns: new[] { "Quantity", "UnitPrice" },
                values: new object[] { 3, 58000m });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 1,
                column: "TotalAmount",
                value: 37000m);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 2,
                column: "TotalAmount",
                value: 50000m);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 3,
                column: "TotalAmount",
                value: 102000m);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 4,
                column: "TotalAmount",
                value: 118000m);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 5,
                column: "TotalAmount",
                value: 84000m);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 6,
                column: "TotalAmount",
                value: 185000m);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 7,
                column: "TotalAmount",
                value: 108000m);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 8,
                column: "TotalAmount",
                value: 96000m);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 9,
                column: "TotalAmount",
                value: 136000m);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 10,
                column: "TotalAmount",
                value: 169000m);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 11,
                column: "TotalAmount",
                value: 215000m);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 12,
                column: "TotalAmount",
                value: 158000m);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 13,
                column: "TotalAmount",
                value: 265000m);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 14,
                column: "TotalAmount",
                value: 270000m);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 15,
                column: "TotalAmount",
                value: 174000m);

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 1,
                columns: new[] { "Price", "ProductName" },
                values: new object[] { 18500m, "Bánh quy Oreo Socola 133g" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 2,
                columns: new[] { "Price", "ProductName", "StockQuantity" },
                values: new object[] { 10000m, "Nước ngọt Coca-Cola Lon 330ml", 240 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 3,
                columns: new[] { "Price", "ProductName" },
                values: new object[] { 34000m, "Sữa tươi tiệt trùng Vinamilk 100% 1L" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 4,
                columns: new[] { "Price", "ProductName", "StockQuantity" },
                values: new object[] { 118000m, "Thùng 30 gói Mì Hảo Hảo Tôm Chua Cay", 65 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 5,
                columns: new[] { "Price", "ProductName", "StockQuantity" },
                values: new object[] { 42000m, "Nước mắm Nam Ngư Đệ Nhị Chai 750ml", 75 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 6,
                columns: new[] { "Price", "ProductName", "StockQuantity" },
                values: new object[] { 185000m, "Gạo thơm đặc sản ST25 Ông Cua Túi 5kg", 40 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 7,
                columns: new[] { "Price", "ProductName", "StockQuantity" },
                values: new object[] { 54000m, "Xúc xích tiệt trùng Vissan Dinh dưỡng 500g", 55 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 8,
                columns: new[] { "Price", "ProductName", "StockQuantity" },
                values: new object[] { 32000m, "Cá ngừ ngâm dầu Hạ Long Hộp 175g", 80 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 9,
                columns: new[] { "Price", "ProductName", "StockQuantity" },
                values: new object[] { 68000m, "Cà phê hòa tan Trung Nguyên G7 (Hộp 21 gói)", 95 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 10,
                columns: new[] { "Price", "ProductName", "StockQuantity" },
                values: new object[] { 169000m, "Dầu gội Clear Mát Lạnh Bạc Hà Chai 630g", 45 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 11,
                columns: new[] { "Price", "ProductName", "StockQuantity" },
                values: new object[] { 215000m, "Nước giặt OMO Matic Cửa Trước Túi 3.6kg", 38 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 12,
                columns: new[] { "Price", "ProductName", "StockQuantity" },
                values: new object[] { 79000m, "Lốc 10 cuộn Khăn giấy lụa Puri Cao cấp", 60 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 13,
                columns: new[] { "Price", "ProductName", "StockQuantity" },
                values: new object[] { 265000m, "Tã quần Bobby Siêu Thấm Size L (Gói 54 miếng)", 30 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 14,
                columns: new[] { "Price", "ProductName", "StockQuantity" },
                values: new object[] { 135000m, "Táo Envy New Zealand Nhập khẩu (Hộp 1kg)", 25 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 15,
                columns: new[] { "Price", "ProductName" },
                values: new object[] { 58000m, "Vỉ 4 viên Pin Kiềm Energizer Max AA" });
        }
    }
}
