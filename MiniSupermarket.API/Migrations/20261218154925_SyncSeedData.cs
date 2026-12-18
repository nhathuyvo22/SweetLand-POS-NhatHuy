using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class SyncSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description" },
                values: new object[,]
                {
                    { 7, "Bánh quy bơ", "Các loại bánh quy bơ nhập khẩu" },
                    { 8, "Bánh quy socola", "Bánh quy có nhân hoặc phủ socola" },
                    { 9, "Chocolate đen", "Chocolate đen với nhiều hàm lượng cacao" },
                    { 10, "Chocolate sữa", "Chocolate sữa nhập khẩu" },
                    { 11, "Kẹo trái cây", "Kẹo cứng hương vị trái cây" },
                    { 12, "Bánh snack", "Snack đóng gói nhiều hương vị" },
                    { 13, "Bánh gạo", "Bánh gạo giòn và bánh gạo ăn nhẹ" },
                    { 14, "Kẹo bạc hà", "Kẹo bạc hà và kẹo the mát" },
                    { 15, "Bánh quy nhân kem", "Bánh quy kẹp nhân kem" },
                    { 16, "Ngũ cốc ăn vặt", "Ngũ cốc đóng gói dùng làm đồ ăn nhẹ" }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { 4, "Quận 12, TP. Hồ Chí Minh", "Nguyễn Thị Mai", "Chuẩn", "0934567890", 30 },
                    { 5, "Quận 12, TP. HCM", "Phạm Minh Đức", "Bạc", "0901234501", 80 },
                    { 6, "Thủ Đức, TP. HCM", "Hoàng Thị Lan", "Vàng", "0901234502", 220 }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber" },
                values: new object[] { 7, "Quận Bình Thạnh, TP. HCM", "Võ Quốc Bảo", "Chuẩn", "0901234503" });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { 8, "Quận Tân Bình, TP. HCM", "Đặng Ngọc Hân", "Vàng", "0901234504", 350 },
                    { 9, "Quận 7, TP. HCM", "Bùi Minh Khang", "Chuẩn", "0901234505", 30 },
                    { 10, "Quận Phú Nhuận, TP. HCM", "Đỗ Thị Thu", "Bạc", "0901234506", 120 },
                    { 11, "Quận 10, TP. HCM", "Ngô Thành Nam", "Vàng", "0901234507", 500 },
                    { 12, "Quận 5, TP. HCM", "Dương Mỹ Linh", "Chuẩn", "0901234508", 15 },
                    { 13, "Quận 8, TP. HCM", "Trương Hoàng Phúc", "Bạc", "0901234509", 75 },
                    { 14, "Quận Bình Tân, TP. HCM", "Lý Thanh Tâm", "Chuẩn", "0901234510", 10 },
                    { 15, "Quận 11, TP. HCM", "Mai Quốc Hưng", "Vàng", "0901234511", 180 }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CashierUsername", "CreatedDate", "CustomerId", "FinalAmount", "OrderCode", "TotalItems" },
                values: new object[,]
                {
                    { 1, "cashier01", new DateTime(2026, 12, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 85000m, "SL-20261212-001", 1 },
                    { 2, "cashier02", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 70000m, "SL-20261212-002", 2 },
                    { 3, "cashier03", new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 216000m, "SL-20261212-003", 3 }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[,]
                {
                    { 1, "SL000001", 1, 65000m, "Bánh quy bơ Danish", 85000m, 50, "Hộp" },
                    { 6, "SL000006", 5, 42000m, "Kẹo dẻo Haribo Goldbears", 55000m, 60, "Gói" },
                    { 8, "SL000008", 3, 35000m, "Snack khoai tây Pringles", 49000m, 45, "Lon" },
                    { 10, "SL000010", 4, 32000m, "Bánh wafer Loacker", 45000m, 65, "Gói" },
                    { 14, "SL000014", 5, 30000m, "Marshmallow vị dâu", 42000m, 35, "Gói" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "FullName", "IsActive", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 1, "Admin Sweet Land", true, "AQAAAAIAAYagAAAAEM/uzgapRdpNhgha4g42XCSoMu0EyrMvFClJpJMYNy9L5q1Y8nb/I7m5TZrRSnY3PA==", "Admin", "admin" },
                    { 2, "Nguyễn Văn An", true, "AQAAAAIAAYagAAAAENRddZLagKTm2DsSGjdgPFicP+aljRwDkpn2iUXDehY9bZcfuWetrXaKOScTXKBoow==", "Cashier", "cashier01" },
                    { 3, "Trần Thị Bình", true, "AQAAAAIAAYagAAAAEHBJCqDWwCrqWTesS+TyenL6dqfbb7OK+Pc0Mjo86Y6oqXKxAubQc+RDdnyF8NxubQ==", "Cashier", "cashier02" },
                    { 4, "Lê Hoàng Nam", true, "AQAAAAIAAYagAAAAEJyvUcD2Ci+aei04Ejf8PN90ynisajPVx1seqXPKZG3DFTo3yzwpGe1QoWssaAYTFg==", "Cashier", "cashier03" },
                    { 5, "Phạm Minh Anh", true, "AQAAAAIAAYagAAAAEE5oCHHEMApUnUK8/mTA7YtUe1FPJkDBe2WuKhl/9lgjIATZV69JJtXqAkWnzOKhkQ==", "Cashier", "cashier04" },
                    { 6, "Võ Thanh Tùng", true, "AQAAAAIAAYagAAAAEJ8ppvwmISvNSJBL5zPKIqZeH73iPOPwdnCJwg4pDwRsKQr3uM16ziLoj+25Gaf33Q==", "Cashier", "cashier05" },
                    { 7, "Đặng Ngọc Mai", true, "AQAAAAIAAYagAAAAEFEDeZI23e+2GVrNj2mYAmhSQSFVYkv4vvGE+FQ+kMgiEBgoeTn98dxQG7+bMp47Uw==", "Cashier", "cashier06" },
                    { 8, "Bùi Quốc Huy", true, "AQAAAAIAAYagAAAAEDrvVQ+Z2qkYj9yFSoF9kd9XJoKSI8jJblHjPVCi1UFzsRCyKStVIDUQIVGtcAayCw==", "Cashier", "cashier07" },
                    { 9, "Hoàng Thu Hà", true, "AQAAAAIAAYagAAAAEPdvYdeT6GNE3sWxcQgcoBLywWxr7ymlTd7oje0jabgQiyaxKpUDATn6hK7zCleHWw==", "Cashier", "cashier08" },
                    { 10, "Nguyễn Thành Đạt", true, "AQAAAAIAAYagAAAAEB/kato9hfyCtifOX3N3j39liHSVM2iyKrKTR7dCL4Lmworzq9QPpXjiNEJ/b1nd0w==", "Warehouse", "warehouse01" },
                    { 11, "Trần Quốc Bảo", true, "AQAAAAIAAYagAAAAEJepfS+lZYhKqbbiCYw+ce+plRyEihh/AwSsBOWMTLj9AbwEapX/N2JDqWlRaYq69Q==", "Warehouse", "warehouse02" },
                    { 12, "Lê Thị Ngọc", true, "AQAAAAIAAYagAAAAEJVjOCTXeQqYiUpUYCXLt0yVHJ9mcE8hEf3Qvru6OAdtCRQXcbObQDhELsGF9VCvkA==", "Warehouse", "warehouse03" },
                    { 13, "Phạm Văn Long", true, "AQAAAAIAAYagAAAAEJ0tZPnT9CVWv3abIgPaNYVRnXp3B+asYLnJBB61MjgCfEyfVbxDE+m7QpZJNoQAoQ==", "Warehouse", "warehouse04" },
                    { 14, "Đỗ Minh Khang", true, "AQAAAAIAAYagAAAAEP7duGHOq96uKp0udFaSEVOKsZbfzOH52rVYUtKQtMxtuvnmY3729NxZ+Vvjv09VIA==", "Warehouse", "warehouse05" },
                    { 15, "Trần Minh Tuấn", true, "AQAAAAIAAYagAAAAEMLbiHP8Ah9ZCgB3OdKPwTBlypgEhGxbYHVSLlx91L9NWZTICVAGSn+mk//9aeKYgA==", "Admin", "admin02" }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[] { 1, 85000m, 1, 1, 1, 85000m });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CashierUsername", "CreatedDate", "CustomerId", "FinalAmount", "OrderCode", "TotalItems" },
                values: new object[,]
                {
                    { 4, "cashier04", new DateTime(2026, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 59000m, "SL-20261212-004", 1 },
                    { 5, "cashier05", new DateTime(2026, 12, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 50000m, "SL-20261212-005", 2 },
                    { 6, "cashier06", new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 165000m, "SL-20261212-006", 3 },
                    { 7, "cashier07", new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, 30000m, "SL-20261212-007", 1 },
                    { 8, "cashier08", new DateTime(2026, 12, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, 98000m, "SL-20261212-008", 2 },
                    { 9, "cashier01", new DateTime(2026, 12, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 9, 117000m, "SL-20261212-009", 3 },
                    { 10, "cashier02", new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 45000m, "SL-20261212-010", 1 },
                    { 11, "cashier03", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 70000m, "SL-20261212-011", 2 },
                    { 12, "cashier04", new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 66000m, "SL-20261212-012", 3 },
                    { 13, "cashier05", new DateTime(2026, 11, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 65000m, "SL-20261212-013", 1 },
                    { 14, "cashier06", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 84000m, "SL-20261212-014", 2 },
                    { 15, "cashier07", new DateTime(2026, 11, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 207000m, "SL-20261212-015", 3 }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[,]
                {
                    { 2, "SL000002", 8, 25000m, "Bánh quy socola Oreo", 35000m, 80, "Gói" },
                    { 3, "SL000003", 15, 55000m, "Bánh quy nhân kem Lotus", 72000m, 40, "Hộp" },
                    { 4, "SL000004", 9, 45000m, "Chocolate đen Hershey", 59000m, 35, "Thanh" },
                    { 5, "SL000005", 10, 18000m, "Chocolate sữa KitKat", 25000m, 100, "Thanh" },
                    { 7, "SL000007", 11, 22000m, "Kẹo trái cây Alpenliebe", 30000m, 70, "Gói" },
                    { 9, "SL000009", 12, 28000m, "Snack rong biển Tao Kae Noi", 39000m, 55, "Gói" },
                    { 11, "SL000011", 13, 26000m, "Bánh gạo Orion", 35000m, 50, "Gói" },
                    { 12, "SL000012", 14, 15000m, "Kẹo bạc hà Mentos", 22000m, 90, "Cuộn" },
                    { 13, "SL000013", 7, 48000m, "Bánh quy bơ LU", 65000m, 40, "Hộp" },
                    { 15, "SL000015", 16, 52000m, "Ngũ cốc ăn vặt Kellogg's", 69000m, 30, "Hộp" }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 2, 70000m, 2, 2, 2, 35000m },
                    { 3, 216000m, 3, 3, 3, 72000m },
                    { 4, 59000m, 4, 4, 1, 59000m },
                    { 5, 50000m, 5, 5, 2, 25000m },
                    { 6, 165000m, 6, 6, 3, 55000m },
                    { 7, 30000m, 7, 7, 1, 30000m },
                    { 8, 98000m, 8, 8, 2, 49000m },
                    { 9, 117000m, 9, 9, 3, 39000m },
                    { 10, 45000m, 10, 10, 1, 45000m },
                    { 11, 70000m, 11, 11, 2, 35000m },
                    { 12, 66000m, 12, 12, 3, 22000m },
                    { 13, 65000m, 13, 13, 1, 65000m },
                    { 14, 84000m, 14, 14, 2, 42000m },
                    { 15, 207000m, 15, 15, 3, 69000m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 5);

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
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 3);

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

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 16);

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
        }
    }
}
