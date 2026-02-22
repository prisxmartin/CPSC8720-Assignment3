using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Flight.Migrations
{
    /// <inheritdoc />
    public partial class SeedFlights : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Flights",
                columns: new[] { "FlightNumber", "Date", "From", "Price", "To" },
                values: new object[,]
                {
                    { "AA101", new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "New York", 350.00m, "Los Angeles" },
                    { "DL202", new DateTime(2026, 4, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Chicago", 275.00m, "Miami" },
                    { "UA303", new DateTime(2026, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dallas", 310.00m, "Seattle" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Flights",
                keyColumn: "FlightNumber",
                keyValue: "AA101");

            migrationBuilder.DeleteData(
                table: "Flights",
                keyColumn: "FlightNumber",
                keyValue: "DL202");

            migrationBuilder.DeleteData(
                table: "Flights",
                keyColumn: "FlightNumber",
                keyValue: "UA303");
        }
    }
}
