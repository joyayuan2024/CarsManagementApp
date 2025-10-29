using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CarsManagementApp.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Cars",
                columns: table => new
                {
                    CarId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VIN = table.Column<string>(type: "nvarchar(17)", maxLength: 17, nullable: false),
                    Make = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Model = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Color = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    DateAdded = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cars", x => x.CarId);
                });

            migrationBuilder.InsertData(
                table: "Cars",
                columns: new[] { "CarId", "Color", "DateAdded", "Make", "Model", "Price", "Status", "VIN", "Year" },
                values: new object[,]
                {
                    { 1, "Silver", new DateTime(2024, 1, 15, 10, 0, 0, 0, DateTimeKind.Unspecified), "Toyota", "Camry", 28500.00m, "Available", "1HGBH41JXMN109186", 2023 },
                    { 2, "Black", new DateTime(2024, 2, 10, 14, 30, 0, 0, DateTimeKind.Unspecified), "Honda", "Accord", 26800.00m, "Available", "2HGFG12889H543210", 2022 },
                    { 3, "Red", new DateTime(2024, 3, 5, 9, 15, 0, 0, DateTimeKind.Unspecified), "Ford", "Mustang", 45000.00m, "Available", "3VWFE21C04M000001", 2024 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Cars_VIN",
                table: "Cars",
                column: "VIN",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Cars");
        }
    }
}
