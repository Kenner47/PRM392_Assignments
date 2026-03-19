using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InfrastructureLayer.Migrations
{
    /// <inheritdoc />
    public partial class UpdateUserSeedWithHashedPassword : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                column: "Password",
                value: "$2a$11$KxZ1G6y0zGHhZGPWFKLhYuQxDZXJvQzZVGz6xXF3q0RWXCqJFVxHa");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                column: "Password",
                value: "$2a$11$KxZ1G6y0zGHhZGPWFKLhYuQxDZXJvQzZVGz6xXF3q0RWXCqJFVxHa");

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Address", "AuthProvider", "AvatarUrl", "CompanyName", "ContactPerson", "CreatedAt", "Email", "FullName", "GoogleId", "Password", "Phone", "RefreshToken", "RefreshTokenExpiryTime", "Role", "Status", "TaxCode", "UpdatedAt" },
                values: new object[] { new Guid("cccccccc-cccc-cccc-cccc-cccccccccc01"), "HCM", "Local", null, "Yonex Vietnam", "Nguyễn Văn A", new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc), "supplier@gmail.com", "Nhà cung cấp Yonex", null, "$2a$11$KxZ1G6y0zGHhZGPWFKLhYuQxDZXJvQzZVGz6xXF3q0RWXCqJFVxHa", "0922222222", null, null, 4, 1, "0123456789", new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Utc) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccc01"));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                column: "Password",
                value: "$2a$11$3NBKQXMy5R3jWJ6G.SIgfekyiTXrpt4pT9O9sEEULRPi4aRydMOfi");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                column: "Password",
                value: "<$2a$11$oIOdA4wcMDKtM7bBFcPpnOJ6Xn1sLLpjYYdgyXFd3ALyAZYSegcsi>");
        }
    }
}
