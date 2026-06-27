using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace movieArchieve.Migrations
{
    /// <inheritdoc />
    public partial class AddLanguageAndSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "releaseDate",
                table: "movie",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldNullable: true);

            migrationBuilder.InsertData(
                table: "actor",
                columns: new[] { "actorID", "age", "fullName" },
                values: new object[,]
                {
                    { 1, 49, "Leonardo DiCaprio" },
                    { 2, 53, "Matt Damon" },
                    { 3, 48, "Kate Winslet" },
                    { 4, 72, "Liam Neeson" },
                    { 5, 30, "Ivana Baquero" },
                    { 6, 60, "Brad Pitt" },
                    { 7, 54, "Edward Norton" },
                    { 8, 29, "Timothée Chalamet" },
                    { 9, 27, "Sophia Lillis" },
                    { 10, 43, "Elijah Wood" }
                });

            migrationBuilder.InsertData(
                table: "director",
                columns: new[] { "directorID", "age", "fullName", "rating" },
                values: new object[,]
                {
                    { 1, 54, "Christopher Nolan", 9.1999999999999993 },
                    { 2, 81, "Martin Scorsese", 9.0 },
                    { 3, 61, "Quentin Tarantino", 8.9000000000000004 },
                    { 4, 77, "Steven Spielberg", 9.0999999999999996 },
                    { 5, 69, "James Cameron", 8.6999999999999993 },
                    { 6, 86, "Ridley Scott", 8.5 },
                    { 7, 62, "David Fincher", 8.8000000000000007 },
                    { 8, 56, "Denis Villeneuve", 8.9000000000000004 },
                    { 9, 60, "Guillermo del Toro", 8.5999999999999996 },
                    { 10, 63, "Peter Jackson", 8.8000000000000007 }
                });

            migrationBuilder.InsertData(
                table: "genre",
                columns: new[] { "genreID", "genreName", "movieGenresID" },
                values: new object[,]
                {
                    { 1, "Action", 0 },
                    { 2, "Drama", 0 },
                    { 3, "Sci-Fi", 0 },
                    { 4, "Thriller", 0 },
                    { 5, "Fantasy", 0 },
                    { 6, "Crime", 0 },
                    { 7, "Romance", 0 },
                    { 8, "War", 0 },
                    { 9, "Horror", 0 },
                    { 10, "Adventure", 0 }
                });

            migrationBuilder.InsertData(
                table: "movieGenre",
                columns: new[] { "genreID", "movieID", "Genre", "Movie" },
                values: new object[,]
                {
                    { 3, 1, null, null },
                    { 4, 1, null, null },
                    { 6, 2, null, null },
                    { 6, 3, null, null },
                    { 8, 4, null, null },
                    { 7, 5, null, null },
                    { 1, 6, null, null },
                    { 2, 7, null, null },
                    { 3, 8, null, null },
                    { 5, 9, null, null },
                    { 10, 10, null, null }
                });

            migrationBuilder.InsertData(
                table: "movieLang",
                columns: new[] { "languageID", "langName" },
                values: new object[,]
                {
                    { 1, "English" },
                    { 2, "French" },
                    { 3, "Spanish" },
                    { 4, "German" },
                    { 5, "Italian" },
                    { 6, "Japanese" },
                    { 7, "Korean" },
                    { 8, "Portuguese" },
                    { 9, "Turkish" },
                    { 10, "Arabic" }
                });

            migrationBuilder.InsertData(
                table: "user",
                columns: new[] { "userID", "createdAt", "email", "passwordHash", "username" },
                values: new object[,]
                {
                    { 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "alice@mail.com", "hash1", "alice" },
                    { 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "bob@mail.com", "hash2", "bob" },
                    { 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "charlie@mail.com", "hash3", "charlie" },
                    { 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "diana@mail.com", "hash4", "diana" },
                    { 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "eve@mail.com", "hash5", "eve" },
                    { 6, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "frank@mail.com", "hash6", "frank" },
                    { 7, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "grace@mail.com", "hash7", "grace" },
                    { 8, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "henry@mail.com", "hash8", "henry" },
                    { 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "iris@mail.com", "hash9", "iris" },
                    { 10, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "jack@mail.com", "hash10", "jack" }
                });

            migrationBuilder.InsertData(
                table: "movie",
                columns: new[] { "movieID", "directorID", "languageID", "overview", "rating", "releaseDate", "runtimeMinutes", "title" },
                values: new object[,]
                {
                    { 1, 1, 1, "A thief enters dreams to steal secrets.", 8.8000000000000007, new DateTime(2010, 7, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 148, "Inception" },
                    { 2, 2, 1, "An undercover cop infiltrates the mob.", 8.5, new DateTime(2006, 10, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 151, "The Departed" },
                    { 3, 3, 1, "Interconnected stories of crime in LA.", 8.9000000000000004, new DateTime(1994, 10, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 154, "Pulp Fiction" },
                    { 4, 4, 1, "A businessman saves Jewish lives in WWII.", 9.0, new DateTime(1993, 12, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 195, "Schindlers List" },
                    { 5, 5, 1, "A love story aboard the doomed ship.", 7.9000000000000004, new DateTime(1997, 12, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), 194, "Titanic" },
                    { 6, 6, 1, "A Roman general seeks revenge.", 8.5, new DateTime(2000, 5, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 155, "Gladiator" },
                    { 7, 7, 1, "An insomniac forms an underground fight club.", 8.8000000000000007, new DateTime(1999, 10, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 139, "Fight Club" },
                    { 8, 8, 1, "A noble family controls a desert planet.", 8.0, new DateTime(2021, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 155, "Dune" },
                    { 9, 9, 4, "A girl escapes into a fantasy world.", 8.1999999999999993, new DateTime(2006, 10, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 118, "Pans Labyrinth" },
                    { 10, 10, 1, "A hobbit carries a ring to be destroyed.", 8.8000000000000007, new DateTime(2001, 12, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), 178, "The Lord of the Rings" }
                });

            migrationBuilder.InsertData(
                table: "watchlist",
                columns: new[] { "watchlistID", "createdAt", "listName", "userID" },
                values: new object[,]
                {
                    { 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "My Favorites", 1 },
                    { 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Watch Later", 2 },
                    { 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Top Picks", 3 },
                    { 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Classics", 4 },
                    { 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Action List", 5 },
                    { 6, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Drama List", 6 },
                    { 7, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sci-Fi List", 7 },
                    { 8, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Fantasy List", 8 },
                    { 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Crime List", 9 },
                    { 10, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "All Time Best", 10 }
                });

            migrationBuilder.InsertData(
                table: "movieActor",
                columns: new[] { "actorID", "movieID", "charName" },
                values: new object[,]
                {
                    { 1, 1, "Dom Cobb" },
                    { 2, 2, "Billy Costigan" },
                    { 6, 3, "Vincent Vega" },
                    { 4, 4, "Oskar Schindler" },
                    { 3, 5, "Rose DeWitt" },
                    { 2, 6, "Maximus" },
                    { 6, 7, "Tyler Durden" },
                    { 1, 8, "Paul Atreides" },
                    { 5, 9, "Ofelia" },
                    { 4, 10, "Frodo Baggins" }
                });

            migrationBuilder.InsertData(
                table: "rating",
                columns: new[] { "ratingID", "createdAt", "movieID", "score", "userID" },
                values: new object[,]
                {
                    { 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 9.0, 1 },
                    { 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 8.0, 2 },
                    { 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 10.0, 3 },
                    { 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 9.0, 4 },
                    { 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 8.0, 5 },
                    { 6, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 9.0, 6 },
                    { 7, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, 10.0, 7 },
                    { 8, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, 8.0, 8 },
                    { 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 9, 9.0, 9 },
                    { 10, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 10.0, 10 }
                });

            migrationBuilder.InsertData(
                table: "review",
                columns: new[] { "reviewID", "content", "createdAt", "movieID", "updatedAt", "userID" },
                values: new object[,]
                {
                    { 1, "Absolutely mind-blowing film!", new DateTime(2026, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, new DateTime(2026, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 1 },
                    { 2, "A masterpiece of storytelling.", new DateTime(2026, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, new DateTime(2026, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 2 },
                    { 3, "Changed the way I see cinema.", new DateTime(2026, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, new DateTime(2026, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 3 },
                    { 4, "Deeply emotional and powerful.", new DateTime(2026, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, new DateTime(2026, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 4 },
                    { 5, "A timeless love story.", new DateTime(2026, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, new DateTime(2026, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 5 },
                    { 6, "Epic action from start to finish.", new DateTime(2026, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, new DateTime(2026, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 6 },
                    { 7, "Dark, twisted, and brilliant.", new DateTime(2026, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, new DateTime(2026, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 7 },
                    { 8, "Visually stunning sci-fi epic.", new DateTime(2026, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, new DateTime(2026, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 8 },
                    { 9, "A beautiful dark fantasy.", new DateTime(2026, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 9, new DateTime(2026, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 9 },
                    { 10, "The greatest fantasy ever made.", new DateTime(2026, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, new DateTime(2026, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 10 }
                });

            migrationBuilder.InsertData(
                table: "watchlistMovie",
                columns: new[] { "movieID", "watchlistID" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 2, 2 },
                    { 3, 3 },
                    { 4, 4 },
                    { 5, 5 },
                    { 6, 6 },
                    { 7, 7 },
                    { 8, 8 },
                    { 9, 9 },
                    { 10, 10 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "actor",
                keyColumn: "actorID",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "actor",
                keyColumn: "actorID",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "actor",
                keyColumn: "actorID",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "actor",
                keyColumn: "actorID",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "genre",
                keyColumn: "genreID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "genre",
                keyColumn: "genreID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "genre",
                keyColumn: "genreID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "genre",
                keyColumn: "genreID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "genre",
                keyColumn: "genreID",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "genre",
                keyColumn: "genreID",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "genre",
                keyColumn: "genreID",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "genre",
                keyColumn: "genreID",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "genre",
                keyColumn: "genreID",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "genre",
                keyColumn: "genreID",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "movieActor",
                keyColumns: new[] { "actorID", "movieID" },
                keyValues: new object[] { 1, 1 });

            migrationBuilder.DeleteData(
                table: "movieActor",
                keyColumns: new[] { "actorID", "movieID" },
                keyValues: new object[] { 2, 2 });

            migrationBuilder.DeleteData(
                table: "movieActor",
                keyColumns: new[] { "actorID", "movieID" },
                keyValues: new object[] { 6, 3 });

            migrationBuilder.DeleteData(
                table: "movieActor",
                keyColumns: new[] { "actorID", "movieID" },
                keyValues: new object[] { 4, 4 });

            migrationBuilder.DeleteData(
                table: "movieActor",
                keyColumns: new[] { "actorID", "movieID" },
                keyValues: new object[] { 3, 5 });

            migrationBuilder.DeleteData(
                table: "movieActor",
                keyColumns: new[] { "actorID", "movieID" },
                keyValues: new object[] { 2, 6 });

            migrationBuilder.DeleteData(
                table: "movieActor",
                keyColumns: new[] { "actorID", "movieID" },
                keyValues: new object[] { 6, 7 });

            migrationBuilder.DeleteData(
                table: "movieActor",
                keyColumns: new[] { "actorID", "movieID" },
                keyValues: new object[] { 1, 8 });

            migrationBuilder.DeleteData(
                table: "movieActor",
                keyColumns: new[] { "actorID", "movieID" },
                keyValues: new object[] { 5, 9 });

            migrationBuilder.DeleteData(
                table: "movieActor",
                keyColumns: new[] { "actorID", "movieID" },
                keyValues: new object[] { 4, 10 });

            migrationBuilder.DeleteData(
                table: "movieGenre",
                keyColumns: new[] { "genreID", "movieID" },
                keyValues: new object[] { 3, 1 });

            migrationBuilder.DeleteData(
                table: "movieGenre",
                keyColumns: new[] { "genreID", "movieID" },
                keyValues: new object[] { 4, 1 });

            migrationBuilder.DeleteData(
                table: "movieGenre",
                keyColumns: new[] { "genreID", "movieID" },
                keyValues: new object[] { 6, 2 });

            migrationBuilder.DeleteData(
                table: "movieGenre",
                keyColumns: new[] { "genreID", "movieID" },
                keyValues: new object[] { 6, 3 });

            migrationBuilder.DeleteData(
                table: "movieGenre",
                keyColumns: new[] { "genreID", "movieID" },
                keyValues: new object[] { 8, 4 });

            migrationBuilder.DeleteData(
                table: "movieGenre",
                keyColumns: new[] { "genreID", "movieID" },
                keyValues: new object[] { 7, 5 });

            migrationBuilder.DeleteData(
                table: "movieGenre",
                keyColumns: new[] { "genreID", "movieID" },
                keyValues: new object[] { 1, 6 });

            migrationBuilder.DeleteData(
                table: "movieGenre",
                keyColumns: new[] { "genreID", "movieID" },
                keyValues: new object[] { 2, 7 });

            migrationBuilder.DeleteData(
                table: "movieGenre",
                keyColumns: new[] { "genreID", "movieID" },
                keyValues: new object[] { 3, 8 });

            migrationBuilder.DeleteData(
                table: "movieGenre",
                keyColumns: new[] { "genreID", "movieID" },
                keyValues: new object[] { 5, 9 });

            migrationBuilder.DeleteData(
                table: "movieGenre",
                keyColumns: new[] { "genreID", "movieID" },
                keyValues: new object[] { 10, 10 });

            migrationBuilder.DeleteData(
                table: "movieLang",
                keyColumn: "languageID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "movieLang",
                keyColumn: "languageID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "movieLang",
                keyColumn: "languageID",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "movieLang",
                keyColumn: "languageID",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "movieLang",
                keyColumn: "languageID",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "movieLang",
                keyColumn: "languageID",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "movieLang",
                keyColumn: "languageID",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "movieLang",
                keyColumn: "languageID",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "rating",
                keyColumn: "ratingID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "rating",
                keyColumn: "ratingID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "rating",
                keyColumn: "ratingID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "rating",
                keyColumn: "ratingID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "rating",
                keyColumn: "ratingID",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "rating",
                keyColumn: "ratingID",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "rating",
                keyColumn: "ratingID",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "rating",
                keyColumn: "ratingID",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "rating",
                keyColumn: "ratingID",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "rating",
                keyColumn: "ratingID",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "review",
                keyColumn: "reviewID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "review",
                keyColumn: "reviewID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "review",
                keyColumn: "reviewID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "review",
                keyColumn: "reviewID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "review",
                keyColumn: "reviewID",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "review",
                keyColumn: "reviewID",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "review",
                keyColumn: "reviewID",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "review",
                keyColumn: "reviewID",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "review",
                keyColumn: "reviewID",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "review",
                keyColumn: "reviewID",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "watchlistMovie",
                keyColumns: new[] { "movieID", "watchlistID" },
                keyValues: new object[] { 1, 1 });

            migrationBuilder.DeleteData(
                table: "watchlistMovie",
                keyColumns: new[] { "movieID", "watchlistID" },
                keyValues: new object[] { 2, 2 });

            migrationBuilder.DeleteData(
                table: "watchlistMovie",
                keyColumns: new[] { "movieID", "watchlistID" },
                keyValues: new object[] { 3, 3 });

            migrationBuilder.DeleteData(
                table: "watchlistMovie",
                keyColumns: new[] { "movieID", "watchlistID" },
                keyValues: new object[] { 4, 4 });

            migrationBuilder.DeleteData(
                table: "watchlistMovie",
                keyColumns: new[] { "movieID", "watchlistID" },
                keyValues: new object[] { 5, 5 });

            migrationBuilder.DeleteData(
                table: "watchlistMovie",
                keyColumns: new[] { "movieID", "watchlistID" },
                keyValues: new object[] { 6, 6 });

            migrationBuilder.DeleteData(
                table: "watchlistMovie",
                keyColumns: new[] { "movieID", "watchlistID" },
                keyValues: new object[] { 7, 7 });

            migrationBuilder.DeleteData(
                table: "watchlistMovie",
                keyColumns: new[] { "movieID", "watchlistID" },
                keyValues: new object[] { 8, 8 });

            migrationBuilder.DeleteData(
                table: "watchlistMovie",
                keyColumns: new[] { "movieID", "watchlistID" },
                keyValues: new object[] { 9, 9 });

            migrationBuilder.DeleteData(
                table: "watchlistMovie",
                keyColumns: new[] { "movieID", "watchlistID" },
                keyValues: new object[] { 10, 10 });

            migrationBuilder.DeleteData(
                table: "actor",
                keyColumn: "actorID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "actor",
                keyColumn: "actorID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "actor",
                keyColumn: "actorID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "actor",
                keyColumn: "actorID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "actor",
                keyColumn: "actorID",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "actor",
                keyColumn: "actorID",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "movie",
                keyColumn: "movieID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "movie",
                keyColumn: "movieID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "movie",
                keyColumn: "movieID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "movie",
                keyColumn: "movieID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "movie",
                keyColumn: "movieID",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "movie",
                keyColumn: "movieID",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "movie",
                keyColumn: "movieID",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "movie",
                keyColumn: "movieID",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "movie",
                keyColumn: "movieID",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "movie",
                keyColumn: "movieID",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "watchlist",
                keyColumn: "watchlistID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "watchlist",
                keyColumn: "watchlistID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "watchlist",
                keyColumn: "watchlistID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "watchlist",
                keyColumn: "watchlistID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "watchlist",
                keyColumn: "watchlistID",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "watchlist",
                keyColumn: "watchlistID",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "watchlist",
                keyColumn: "watchlistID",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "watchlist",
                keyColumn: "watchlistID",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "watchlist",
                keyColumn: "watchlistID",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "watchlist",
                keyColumn: "watchlistID",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "director",
                keyColumn: "directorID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "director",
                keyColumn: "directorID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "director",
                keyColumn: "directorID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "director",
                keyColumn: "directorID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "director",
                keyColumn: "directorID",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "director",
                keyColumn: "directorID",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "director",
                keyColumn: "directorID",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "director",
                keyColumn: "directorID",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "director",
                keyColumn: "directorID",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "director",
                keyColumn: "directorID",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "movieLang",
                keyColumn: "languageID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "movieLang",
                keyColumn: "languageID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "user",
                keyColumn: "userID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "user",
                keyColumn: "userID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "user",
                keyColumn: "userID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "user",
                keyColumn: "userID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "user",
                keyColumn: "userID",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "user",
                keyColumn: "userID",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "user",
                keyColumn: "userID",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "user",
                keyColumn: "userID",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "user",
                keyColumn: "userID",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "user",
                keyColumn: "userID",
                keyValue: 10);

            migrationBuilder.AlterColumn<DateTime>(
                name: "releaseDate",
                table: "movie",
                type: "datetime(6)",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)");
        }
    }
}
