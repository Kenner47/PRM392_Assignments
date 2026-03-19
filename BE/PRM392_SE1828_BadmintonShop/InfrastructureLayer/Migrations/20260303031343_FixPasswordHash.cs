using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InfrastructureLayer.Migrations
{
    /// <inheritdoc />
    public partial class FixPasswordHash : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                column: "Password",
                value: "$2a$11$EqYkrLLbEFkCPWdjJaBDGOrY8aPr7i6uvS1JpS9ZJ8iz73ltSaP7K");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                column: "Password",
                value: "$2a$11$EqYkrLLbEFkCPWdjJaBDGOrY8aPr7i6uvS1JpS9ZJ8iz73ltSaP7K");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccc01"),
                column: "Password",
                value: "$2a$11$EqYkrLLbEFkCPWdjJaBDGOrY8aPr7i6uvS1JpS9ZJ8iz73ltSaP7K");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccc01"),
                column: "Password",
                value: "$2a$11$KxZ1G6y0zGHhZGPWFKLhYuQxDZXJvQzZVGz6xXF3q0RWXCqJFVxHa");
        }
    }
}
