using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace movieArchieve.Migrations
{
    /// <inheritdoc />
    public partial class AddUserRole : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "role",
                table: "user",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "userID",
                keyValue: 1,
                columns: new[] { "email", "role", "username" },
                values: new object[] { "admin@mail.com", "admin", "admin" });

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "userID",
                keyValue: 2,
                column: "role",
                value: "user");

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "userID",
                keyValue: 3,
                column: "role",
                value: "user");

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "userID",
                keyValue: 4,
                column: "role",
                value: "user");

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "userID",
                keyValue: 5,
                column: "role",
                value: "user");

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "userID",
                keyValue: 6,
                column: "role",
                value: "user");

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "userID",
                keyValue: 7,
                column: "role",
                value: "user");

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "userID",
                keyValue: 8,
                column: "role",
                value: "user");

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "userID",
                keyValue: 9,
                column: "role",
                value: "user");

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "userID",
                keyValue: 10,
                column: "role",
                value: "user");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "role",
                table: "user");

            migrationBuilder.UpdateData(
                table: "user",
                keyColumn: "userID",
                keyValue: 1,
                columns: new[] { "email", "username" },
                values: new object[] { "alice@mail.com", "alice" });
        }
    }
}
