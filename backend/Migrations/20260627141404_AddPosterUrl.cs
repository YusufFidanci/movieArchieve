using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace movieArchieve.Migrations
{
    /// <inheritdoc />
    public partial class AddPosterUrl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "posterUrl",
                table: "movie",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "movie",
                keyColumn: "movieID",
                keyValue: 1,
                column: "posterUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "movie",
                keyColumn: "movieID",
                keyValue: 2,
                column: "posterUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "movie",
                keyColumn: "movieID",
                keyValue: 3,
                column: "posterUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "movie",
                keyColumn: "movieID",
                keyValue: 4,
                column: "posterUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "movie",
                keyColumn: "movieID",
                keyValue: 5,
                column: "posterUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "movie",
                keyColumn: "movieID",
                keyValue: 6,
                column: "posterUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "movie",
                keyColumn: "movieID",
                keyValue: 7,
                column: "posterUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "movie",
                keyColumn: "movieID",
                keyValue: 8,
                column: "posterUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "movie",
                keyColumn: "movieID",
                keyValue: 9,
                column: "posterUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "movie",
                keyColumn: "movieID",
                keyValue: 10,
                column: "posterUrl",
                value: null);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "posterUrl",
                table: "movie");
        }
    }
}
