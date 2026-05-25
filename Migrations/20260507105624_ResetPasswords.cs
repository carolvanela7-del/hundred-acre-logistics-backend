using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HundredAcreLogistics.Migrations
{
    /// <inheritdoc />
    public partial class ResetPasswords : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 56, 23, 927, DateTimeKind.Utc).AddTicks(3342), "$2b$12$bXM1GuuRXx/kj/DgJP/NkuCvO3S.rMayhrinTA/JzTpAVHWRRdoly" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2026, 5, 7, 10, 56, 23, 927, DateTimeKind.Utc).AddTicks(4659), "$2b$12$bXM1GuuRXx/kj/DgJP/NkuCvO3S.rMayhrinTA/JzTpAVHWRRdoly" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
    }
}
