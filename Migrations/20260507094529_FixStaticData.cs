using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HundredAcreLogistics.Migrations
{
    /// <inheritdoc />
    public partial class FixStaticData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2026, 5, 7, 9, 45, 28, 535, DateTimeKind.Utc).AddTicks(1537), "$2a$11$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2uheWG/igi." });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2026, 5, 7, 9, 45, 28, 535, DateTimeKind.Utc).AddTicks(4752), "$2a$11$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2uheWG/igi." });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2026, 5, 7, 6, 52, 26, 37, DateTimeKind.Utc).AddTicks(3429), "$2a$11$2p/Bx8NDoJ7ftBT1YaFTAOHoJ7iKnqafjds2lc6rMHwDG4/ScNVlK" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2026, 5, 7, 6, 52, 26, 274, DateTimeKind.Utc).AddTicks(1668), "$2a$11$DYw6UTrwOA0lA2ga7xKhtuiyH3g9Y1HjZ8sEP.UeObcRXnPDGERou" });
        }
    }
}
