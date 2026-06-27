using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace movieArchieve.Migrations
{
    /// <inheritdoc />
    public partial class AddTrailerUrl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "trailerUrl",
                table: "movie",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "movie",
                keyColumn: "movieID",
                keyValue: 1,
                column: "trailerUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "movie",
                keyColumn: "movieID",
                keyValue: 2,
                column: "trailerUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "movie",
                keyColumn: "movieID",
                keyValue: 3,
                column: "trailerUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "movie",
                keyColumn: "movieID",
                keyValue: 4,
                column: "trailerUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "movie",
                keyColumn: "movieID",
                keyValue: 5,
                column: "trailerUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "movie",
                keyColumn: "movieID",
                keyValue: 6,
                column: "trailerUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "movie",
                keyColumn: "movieID",
                keyValue: 7,
                column: "trailerUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "movie",
                keyColumn: "movieID",
                keyValue: 8,
                column: "trailerUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "movie",
                keyColumn: "movieID",
                keyValue: 9,
                column: "trailerUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "movie",
                keyColumn: "movieID",
                keyValue: 10,
                column: "trailerUrl",
                value: null);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "trailerUrl",
                table: "movie");
        }
    }
}
