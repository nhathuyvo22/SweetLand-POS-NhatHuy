using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class AddSweetLandPosFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ExpiryDate",
                table: "Products",
                type: "datetime(6)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Origin",
                table: "Products",
                type: "varchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<decimal>(
                name: "DiscountAmount",
                table: "Orders",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "DiscountCode",
                table: "Orders",
                type: "varchar(30)",
                maxLength: 30,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "PaymentMethod",
                table: "Orders",
                type: "varchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "Tiền mặt")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 1,
                columns: new[] { "DiscountCode", "PaymentMethod" },
                values: new object[] { null, "Tiền mặt" });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 2,
                columns: new[] { "DiscountCode", "PaymentMethod" },
                values: new object[] { null, "Tiền mặt" });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 3,
                columns: new[] { "DiscountCode", "PaymentMethod" },
                values: new object[] { null, "Tiền mặt" });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 4,
                columns: new[] { "DiscountCode", "PaymentMethod" },
                values: new object[] { null, "Tiền mặt" });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 5,
                columns: new[] { "DiscountCode", "PaymentMethod" },
                values: new object[] { null, "Tiền mặt" });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 6,
                columns: new[] { "DiscountCode", "PaymentMethod" },
                values: new object[] { null, "Tiền mặt" });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 7,
                columns: new[] { "DiscountCode", "PaymentMethod" },
                values: new object[] { null, "Tiền mặt" });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 8,
                columns: new[] { "DiscountCode", "PaymentMethod" },
                values: new object[] { null, "Tiền mặt" });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 9,
                columns: new[] { "DiscountCode", "PaymentMethod" },
                values: new object[] { null, "Tiền mặt" });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 10,
                columns: new[] { "DiscountCode", "PaymentMethod" },
                values: new object[] { null, "Tiền mặt" });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 11,
                columns: new[] { "DiscountCode", "PaymentMethod" },
                values: new object[] { null, "Tiền mặt" });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 12,
                columns: new[] { "DiscountCode", "PaymentMethod" },
                values: new object[] { null, "Tiền mặt" });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 13,
                columns: new[] { "DiscountCode", "PaymentMethod" },
                values: new object[] { null, "Tiền mặt" });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 14,
                columns: new[] { "DiscountCode", "PaymentMethod" },
                values: new object[] { null, "Tiền mặt" });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 15,
                columns: new[] { "DiscountCode", "PaymentMethod" },
                values: new object[] { null, "Tiền mặt" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 1,
                columns: new[] { "ExpiryDate", "Origin" },
                values: new object[] { new DateTime(2027, 10, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Châu Âu" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 2,
                columns: new[] { "ExpiryDate", "Origin" },
                values: new object[] { new DateTime(2027, 9, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Mỹ" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 3,
                columns: new[] { "ExpiryDate", "Origin" },
                values: new object[] { new DateTime(2027, 8, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Châu Âu" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 4,
                columns: new[] { "ExpiryDate", "Origin", "StockQuantity" },
                values: new object[] { new DateTime(2027, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Mỹ", 8 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 5,
                columns: new[] { "ExpiryDate", "Origin" },
                values: new object[] { new DateTime(2027, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nhật Bản" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 6,
                columns: new[] { "ExpiryDate", "Origin" },
                values: new object[] { new DateTime(2027, 7, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Châu Âu" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 7,
                columns: new[] { "ExpiryDate", "Origin" },
                values: new object[] { new DateTime(2027, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Châu Âu" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 8,
                columns: new[] { "ExpiryDate", "Origin" },
                values: new object[] { new DateTime(2027, 6, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Mỹ" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 9,
                columns: new[] { "ExpiryDate", "Origin" },
                values: new object[] { new DateTime(2027, 5, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Hàn Quốc" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 10,
                columns: new[] { "ExpiryDate", "Origin" },
                values: new object[] { new DateTime(2027, 9, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Châu Âu" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 11,
                columns: new[] { "ExpiryDate", "Origin" },
                values: new object[] { new DateTime(2027, 8, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Hàn Quốc" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 12,
                columns: new[] { "ExpiryDate", "Origin" },
                values: new object[] { new DateTime(2027, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nhật Bản" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 13,
                columns: new[] { "ExpiryDate", "Origin" },
                values: new object[] { new DateTime(2027, 10, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Châu Âu" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 14,
                columns: new[] { "ExpiryDate", "Origin", "StockQuantity" },
                values: new object[] { new DateTime(2027, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nhật Bản", 6 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 15,
                columns: new[] { "ExpiryDate", "Origin" },
                values: new object[] { new DateTime(2027, 7, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Mỹ" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExpiryDate",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "Origin",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "DiscountAmount",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "DiscountCode",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "PaymentMethod",
                table: "Orders");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 4,
                column: "StockQuantity",
                value: 35);

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 14,
                column: "StockQuantity",
                value: 35);
        }
    }
}
