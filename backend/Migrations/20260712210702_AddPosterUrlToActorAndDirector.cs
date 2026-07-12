using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace movieArchieve.Migrations
{
    /// <inheritdoc />
    public partial class AddPosterUrlToActorAndDirector : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "posterUrl",
                table: "director",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "posterUrl",
                table: "actor",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "actor",
                keyColumn: "actorID",
                keyValue: 1,
                column: "posterUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "actor",
                keyColumn: "actorID",
                keyValue: 2,
                column: "posterUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "actor",
                keyColumn: "actorID",
                keyValue: 3,
                column: "posterUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "actor",
                keyColumn: "actorID",
                keyValue: 4,
                column: "posterUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "actor",
                keyColumn: "actorID",
                keyValue: 5,
                column: "posterUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "actor",
                keyColumn: "actorID",
                keyValue: 6,
                column: "posterUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "actor",
                keyColumn: "actorID",
                keyValue: 7,
                column: "posterUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "actor",
                keyColumn: "actorID",
                keyValue: 8,
                column: "posterUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "actor",
                keyColumn: "actorID",
                keyValue: 9,
                column: "posterUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "actor",
                keyColumn: "actorID",
                keyValue: 10,
                column: "posterUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "director",
                keyColumn: "directorID",
                keyValue: 1,
                column: "posterUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "director",
                keyColumn: "directorID",
                keyValue: 2,
                column: "posterUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "director",
                keyColumn: "directorID",
                keyValue: 3,
                column: "posterUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "director",
                keyColumn: "directorID",
                keyValue: 4,
                column: "posterUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "director",
                keyColumn: "directorID",
                keyValue: 5,
                column: "posterUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "director",
                keyColumn: "directorID",
                keyValue: 6,
                column: "posterUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "director",
                keyColumn: "directorID",
                keyValue: 7,
                column: "posterUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "director",
                keyColumn: "directorID",
                keyValue: 8,
                column: "posterUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "director",
                keyColumn: "directorID",
                keyValue: 9,
                column: "posterUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "director",
                keyColumn: "directorID",
                keyValue: 10,
                column: "posterUrl",
                value: null);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "posterUrl",
                table: "director");

            migrationBuilder.DropColumn(
                name: "posterUrl",
                table: "actor");
        }
    }
}
