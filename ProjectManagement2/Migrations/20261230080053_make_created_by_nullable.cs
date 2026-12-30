using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProjectManagement2.Migrations
{
    /// <inheritdoc />
    public partial class make_created_by_nullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Boards_Users_CreatedById",
                table: "Boards");

            migrationBuilder.DropForeignKey(
                name: "FK_Cards_Users_CreatedById",
                table: "Cards");

            migrationBuilder.DropIndex(
                name: "IX_Boards_CreatedById_Name",
                table: "Boards");

            migrationBuilder.AlterColumn<long>(
                name: "CreatedById",
                table: "Cards",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AlterColumn<long>(
                name: "CreatedById",
                table: "Boards",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.CreateIndex(
                name: "IX_Boards_CreatedById_Name",
                table: "Boards",
                columns: new[] { "CreatedById", "Name" },
                unique: true,
                filter: "[CreatedById] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_Boards_Users_CreatedById",
                table: "Boards",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Cards_Users_CreatedById",
                table: "Cards",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Boards_Users_CreatedById",
                table: "Boards");

            migrationBuilder.DropForeignKey(
                name: "FK_Cards_Users_CreatedById",
                table: "Cards");

            migrationBuilder.DropIndex(
                name: "IX_Boards_CreatedById_Name",
                table: "Boards");

            migrationBuilder.AlterColumn<long>(
                name: "CreatedById",
                table: "Cards",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "CreatedById",
                table: "Boards",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Boards_CreatedById_Name",
                table: "Boards",
                columns: new[] { "CreatedById", "Name" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Boards_Users_CreatedById",
                table: "Boards",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Cards_Users_CreatedById",
                table: "Cards",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
