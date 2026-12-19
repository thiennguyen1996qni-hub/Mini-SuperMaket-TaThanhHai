using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class Seed15OrdersAndWardAddresses : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 1,
                columns: new[] { "OrderDate", "TotalAmount" },
                values: new object[] { new DateTime(2026, 12, 19, 8, 15, 0, 0, DateTimeKind.Unspecified), 37000m });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 2,
                columns: new[] { "CustomerId", "OrderDate", "TotalAmount" },
                values: new object[] { 2, new DateTime(2026, 12, 19, 8, 40, 0, 0, DateTimeKind.Unspecified), 50000m });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 3,
                columns: new[] { "CashierUsername", "CustomerId", "OrderDate", "TotalAmount" },
                values: new object[] { "cashier03", 3, new DateTime(2026, 12, 19, 9, 5, 0, 0, DateTimeKind.Unspecified), 102000m });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CashierUsername", "CustomerId", "OrderDate", "TotalAmount" },
                values: new object[,]
                {
                    { 4, "cashier01", 4, new DateTime(2026, 12, 19, 9, 30, 0, 0, DateTimeKind.Unspecified), 118000m },
                    { 5, "cashier04", 5, new DateTime(2026, 12, 19, 10, 0, 0, 0, DateTimeKind.Unspecified), 84000m },
                    { 6, "cashier02", 6, new DateTime(2026, 12, 19, 10, 25, 0, 0, DateTimeKind.Unspecified), 185000m },
                    { 7, "cashier05", 7, new DateTime(2026, 12, 19, 10, 50, 0, 0, DateTimeKind.Unspecified), 108000m },
                    { 8, "cashier03", 8, new DateTime(2026, 12, 19, 11, 15, 0, 0, DateTimeKind.Unspecified), 96000m },
                    { 9, "cashier06", 9, new DateTime(2026, 12, 19, 11, 45, 0, 0, DateTimeKind.Unspecified), 136000m },
                    { 10, "cashier01", 10, new DateTime(2026, 12, 19, 12, 30, 0, 0, DateTimeKind.Unspecified), 169000m },
                    { 11, "cashier04", 11, new DateTime(2026, 12, 19, 13, 10, 0, 0, DateTimeKind.Unspecified), 215000m },
                    { 12, "cashier02", 12, new DateTime(2026, 12, 19, 13, 45, 0, 0, DateTimeKind.Unspecified), 158000m },
                    { 13, "cashier05", 13, new DateTime(2026, 12, 19, 14, 20, 0, 0, DateTimeKind.Unspecified), 265000m },
                    { 14, "cashier06", 14, new DateTime(2026, 12, 19, 14, 55, 0, 0, DateTimeKind.Unspecified), 270000m },
                    { 15, "cashier03", 15, new DateTime(2026, 12, 19, 15, 30, 0, 0, DateTimeKind.Unspecified), 174000m }
                });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 1,
                column: "Address",
                value: "125 Lê Lợi, Phường Bến Thành, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 2,
                column: "Address",
                value: "88 Võ Văn Tần, Phường Xuân Hòa, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 3,
                column: "Address",
                value: "210 Quang Trung, Phường Gò Vấp, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 4,
                column: "Address",
                value: "45 Điện Biên Phủ, Phường Gia Định, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 5,
                column: "Address",
                value: "162 Phan Xích Long, Phường Cầu Kiệu, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 6,
                column: "Address",
                value: "74 Võ Văn Ngân, Phường Thủ Đức, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 7,
                column: "Address",
                value: "19 Nguyễn Thị Thập, Phường Tân Mỹ, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 8,
                column: "Address",
                value: "312 Cộng Hòa, Phường Tân Bình, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 9,
                column: "Address",
                value: "425 Đường 3 Tháng 2, Phường Diên Hồng, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 10,
                column: "Address",
                value: "108 Nguyễn Trãi, Phường Chợ Quán, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 11,
                column: "Address",
                value: "24 Nguyễn Ảnh Thủ, Phường Trung Mỹ Tây, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 12,
                column: "Address",
                value: "278 Lũy Bán Bích, Phường Phú Thạnh, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 13,
                column: "Address",
                value: "514 Tên Lửa, Phường Bình Trị Đông, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 14,
                column: "Address",
                value: "63 Hoàng Diệu, Phường Xóm Chiếu, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 15,
                column: "Address",
                value: "184 Lạc Long Quân, Phường Hòa Bình, TP. HCM");

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 2,
                columns: new[] { "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[] { 2, 2, 5, 10000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 3,
                columns: new[] { "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[] { 3, 3, 3, 34000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 4,
                columns: new[] { "OrderId", "ProductId", "UnitPrice" },
                values: new object[] { 4, 4, 118000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 5,
                columns: new[] { "OrderId", "ProductId", "UnitPrice" },
                values: new object[] { 5, 5, 42000m });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 6, 6, 6, 1, 185000m },
                    { 7, 7, 7, 2, 54000m },
                    { 8, 8, 8, 3, 32000m },
                    { 9, 9, 9, 2, 68000m },
                    { 10, 10, 10, 1, 169000m },
                    { 11, 11, 11, 1, 215000m },
                    { 12, 12, 12, 2, 79000m },
                    { 13, 13, 13, 1, 265000m },
                    { 14, 14, 14, 2, 135000m },
                    { 15, 15, 15, 3, 58000m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 15);

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 1,
                column: "Address",
                value: "125 Lê Lợi, P. Bến Thành, Quận 1, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 2,
                column: "Address",
                value: "88 Võ Văn Tần, P. 6, Quận 3, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 3,
                column: "Address",
                value: "210 Quang Trung, P. 10, Quận Gò Vấp, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 4,
                column: "Address",
                value: "45 Điện Biên Phủ, P. 15, Quận Bình Thạnh, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 5,
                column: "Address",
                value: "162 Phan Xích Long, P. 2, Quận Phú Nhuận, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 6,
                column: "Address",
                value: "74 Võ Văn Ngân, P. Bình Thọ, TP. Thủ Đức, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 7,
                column: "Address",
                value: "19 Nguyễn Thị Thập, P. Tân Phú, Quận 7, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 8,
                column: "Address",
                value: "312 Cộng Hòa, P. 13, Quận Tân Bình, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 9,
                column: "Address",
                value: "425 Đường 3 Tháng 2, P. 12, Quận 10, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 10,
                column: "Address",
                value: "108 Nguyễn Trãi, P. 3, Quận 5, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 11,
                column: "Address",
                value: "24 Nguyễn Ảnh Thủ, P. Trung Mỹ Tây, Quận 12, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 12,
                column: "Address",
                value: "278 Lũy Bán Bích, P. Hòa Thạnh, Quận Tân Phú, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 13,
                column: "Address",
                value: "514 Tên Lửa, P. Bình Trị Đông B, Quận Bình Tân, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 14,
                column: "Address",
                value: "63 Hoàng Diệu, P. 13, Quận 4, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 15,
                column: "Address",
                value: "184 Lạc Long Quân, P. 3, Quận 11, TP. HCM");

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 2,
                columns: new[] { "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[] { 1, 6, 1, 185000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 3,
                columns: new[] { "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[] { 2, 10, 1, 169000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 4,
                columns: new[] { "OrderId", "ProductId", "UnitPrice" },
                values: new object[] { 2, 11, 215000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 5,
                columns: new[] { "OrderId", "ProductId", "UnitPrice" },
                values: new object[] { 3, 9, 68000m });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 1,
                columns: new[] { "OrderDate", "TotalAmount" },
                values: new object[] { new DateTime(2026, 12, 19, 9, 15, 0, 0, DateTimeKind.Unspecified), 222000m });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 2,
                columns: new[] { "CustomerId", "OrderDate", "TotalAmount" },
                values: new object[] { 4, new DateTime(2026, 12, 19, 10, 30, 0, 0, DateTimeKind.Unspecified), 384000m });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 3,
                columns: new[] { "CashierUsername", "CustomerId", "OrderDate", "TotalAmount" },
                values: new object[] { "cashier01", 6, new DateTime(2026, 12, 19, 13, 45, 0, 0, DateTimeKind.Unspecified), 136000m });
        }
    }
}
