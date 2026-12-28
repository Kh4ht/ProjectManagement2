using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProjectManagement2.Migrations
{
    /// <inheritdoc />
    public partial class admin_user_seeding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "Email", "HashedPassword", "IsAdmin", "Username" },
                values: new object[] { 1L, new DateTime(2026, 12, 28, 0, 13, 50, 441, DateTimeKind.Unspecified), null, "$2a$11$gksRyZF7F.jrjD4uS48PGOicUVy1peh2kyueYd5gQWqo6GQrzMHcm", true, "admin" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1L);
        }
    }
}
