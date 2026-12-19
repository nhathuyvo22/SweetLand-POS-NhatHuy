using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class UpdateUsersAdmin01AndPassword123456 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                columns: new[] { "PasswordHash", "Username" },
                values: new object[] { "AQAAAAIAAYagAAAAECw7HxQyqIrw/UvLDfS7SuhX0TnBSdAvAz6uAZsblxiUxe/6OOHLq78165YnvReFyg==", "admin01" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEAJeTdRE0Dj37Y3bbhDb8z2kxdZDXYjOZmVSE8W6Or+SuNHV3fuXmTeoi7yUbTLIsg==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEGNEeDh5agYZSdLDUIji6B0gygAAvwZepStXKSFpC9rBIJ4Xq26W9Z8XweP1JDQGxA==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 4,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEP1Ob84i2u1tzLKxVs8EjvYOPkuzWK2cO/7QFeztp2h9R9hIX5YFbtXpTVyVc3Bp8g==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 5,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEDYjzBqC22zJCTrnzOJbmpT/xW0AapywEvKv/TWmDD8k37VCrm+roycQ92mfg38j/w==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 6,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEEUVQ73XFOiYYYNowEXakSjnWAMBHfxJQsaqOdkb2qoTAiHIiCImrB8U7yqMm/XYfg==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 7,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEBXY5UDqg8XUCl9PI2A8sQFKozG67eeAC9Ls+19D1Yrq80b9/qCSkfxyZ1bnOXfzsw==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 8,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEJqXJy/jEW4LysZo9T1mnoMeV8w1DoGnGEfW9Qe1F5rsPIBDNoH2jpFTWv6nmssgiw==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 9,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAECzN306XCdy7Z0+Q1vLegrM/AU9po2CSaZTGL2w1gAOukUe8nlk+LPBQMovZ9D8xqQ==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 10,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEBWkYgPrVufWowClidTTM1c5irT4AE4/ywHT4gVa0HTygCwhjjBlB/2rN9kVh4RFkg==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 11,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAECoxC1F2GS4dBQYLBcibQeW913oxjrlRrY8Zrtl1EfkzifP2Aqyc9TwtWHjYQq2V+w==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 12,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEA6wpSXp3gONWpGub97K64ypkq2jYLEe9a+LQ/RXHgLR2NGKBU4HpTWXTiXOiX5HxQ==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 13,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEOffVDVapZIBzWZmB50PpFI+FvP0lY84yddfS3Ao8M2Oso+W1Th4g8SgFEz3mA8wSw==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 14,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEPO4MND+E/Y7KCBuznymVl4rZc3WwRQICBLETDda6dV4kL0QN/M7k6aWe9sJbpixxg==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 15,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEF3Dgt3hGJtr4YZZZKF2Vl2tVc/78NZSQHPrn6ZNx8nhTQXcn+gsQLO5iRxT85hp8g==");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                columns: new[] { "PasswordHash", "Username" },
                values: new object[] { "AQAAAAIAAYagAAAAEM/uzgapRdpNhgha4g42XCSoMu0EyrMvFClJpJMYNy9L5q1Y8nb/I7m5TZrRSnY3PA==", "admin" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAENRddZLagKTm2DsSGjdgPFicP+aljRwDkpn2iUXDehY9bZcfuWetrXaKOScTXKBoow==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEHBJCqDWwCrqWTesS+TyenL6dqfbb7OK+Pc0Mjo86Y6oqXKxAubQc+RDdnyF8NxubQ==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 4,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEJyvUcD2Ci+aei04Ejf8PN90ynisajPVx1seqXPKZG3DFTo3yzwpGe1QoWssaAYTFg==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 5,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEE5oCHHEMApUnUK8/mTA7YtUe1FPJkDBe2WuKhl/9lgjIATZV69JJtXqAkWnzOKhkQ==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 6,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEJ8ppvwmISvNSJBL5zPKIqZeH73iPOPwdnCJwg4pDwRsKQr3uM16ziLoj+25Gaf33Q==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 7,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEFEDeZI23e+2GVrNj2mYAmhSQSFVYkv4vvGE+FQ+kMgiEBgoeTn98dxQG7+bMp47Uw==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 8,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEDrvVQ+Z2qkYj9yFSoF9kd9XJoKSI8jJblHjPVCi1UFzsRCyKStVIDUQIVGtcAayCw==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 9,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEPdvYdeT6GNE3sWxcQgcoBLywWxr7ymlTd7oje0jabgQiyaxKpUDATn6hK7zCleHWw==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 10,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEB/kato9hfyCtifOX3N3j39liHSVM2iyKrKTR7dCL4Lmworzq9QPpXjiNEJ/b1nd0w==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 11,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEJepfS+lZYhKqbbiCYw+ce+plRyEihh/AwSsBOWMTLj9AbwEapX/N2JDqWlRaYq69Q==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 12,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEJVjOCTXeQqYiUpUYCXLt0yVHJ9mcE8hEf3Qvru6OAdtCRQXcbObQDhELsGF9VCvkA==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 13,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEJ0tZPnT9CVWv3abIgPaNYVRnXp3B+asYLnJBB61MjgCfEyfVbxDE+m7QpZJNoQAoQ==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 14,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEP7duGHOq96uKp0udFaSEVOKsZbfzOH52rVYUtKQtMxtuvnmY3729NxZ+Vvjv09VIA==");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 15,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEMLbiHP8Ah9ZCgB3OdKPwTBlypgEhGxbYHVSLlx91L9NWZTICVAGSn+mk//9aeKYgA==");
        }
    }
}
