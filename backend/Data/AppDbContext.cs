using Microsoft.EntityFrameworkCore;
using movieArchieve.Entities;
namespace movieArchieve.Data;
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    public DbSet<Actor> actor { get; set; }
    public DbSet<Director> director { get; set; }
    public DbSet<Movie> movie { get; set; }
    public DbSet<MovieActor> movieActor { get; set; }
    public DbSet<MovieGenre> movieGenre { get; set; }
    public DbSet<MovieLang> movieLang { get; set; }
    public DbSet<Genre> genre { get; set; }
    public DbSet<Review> review { get; set; }
    public DbSet<Rating> rating { get; set; }
    public DbSet<WatchlistMovie> watchlistMovie { get; set; }
    public DbSet<Watchlist> watchlist { get; set; }
    public DbSet<User> user { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MovieGenre>()
            .HasKey(mg => new { mg.movieID, mg.genreID });
        modelBuilder.Entity<MovieActor>()
            .HasKey(ml => new { ml.movieID, ml.actorID });
        modelBuilder.Entity<WatchlistMovie>()
            .HasKey(wm => new { wm.watchlistID, wm.movieID });

        modelBuilder.Entity<Actor>().HasData(
            new Actor { actorID = 1, fullName = "Leonardo DiCaprio", age = 49 },
            new Actor { actorID = 2, fullName = "Matt Damon", age = 53 },
            new Actor { actorID = 3, fullName = "Kate Winslet", age = 48 },
            new Actor { actorID = 4, fullName = "Liam Neeson", age = 72 },
            new Actor { actorID = 5, fullName = "Ivana Baquero", age = 30 },
            new Actor { actorID = 6, fullName = "Brad Pitt", age = 60 },
            new Actor { actorID = 7, fullName = "Edward Norton", age = 54 },
            new Actor { actorID = 8, fullName = "Timothée Chalamet", age = 29 },
            new Actor { actorID = 9, fullName = "Sophia Lillis", age = 27 },
            new Actor { actorID = 10, fullName = "Elijah Wood", age = 43 }
        );

        modelBuilder.Entity<Director>().HasData(
            new Director { directorID = 1, fullName = "Christopher Nolan", age = 54, rating = 9.2 },
            new Director { directorID = 2, fullName = "Martin Scorsese", age = 81, rating = 9.0 },
            new Director { directorID = 3, fullName = "Quentin Tarantino", age = 61, rating = 8.9 },
            new Director { directorID = 4, fullName = "Steven Spielberg", age = 77, rating = 9.1 },
            new Director { directorID = 5, fullName = "James Cameron", age = 69, rating = 8.7 },
            new Director { directorID = 6, fullName = "Ridley Scott", age = 86, rating = 8.5 },
            new Director { directorID = 7, fullName = "David Fincher", age = 62, rating = 8.8 },
            new Director { directorID = 8, fullName = "Denis Villeneuve", age = 56, rating = 8.9 },
            new Director { directorID = 9, fullName = "Guillermo del Toro", age = 60, rating = 8.6 },
            new Director { directorID = 10, fullName = "Peter Jackson", age = 63, rating = 8.8 }
        );

        modelBuilder.Entity<Genre>().HasData(
            new Genre { genreID = 1, genreName = "Action" },
            new Genre { genreID = 2, genreName = "Drama" },
            new Genre { genreID = 3, genreName = "Sci-Fi" },
            new Genre { genreID = 4, genreName = "Thriller" },
            new Genre { genreID = 5, genreName = "Fantasy" },
            new Genre { genreID = 6, genreName = "Crime" },
            new Genre { genreID = 7, genreName = "Romance" },
            new Genre { genreID = 8, genreName = "War" },
            new Genre { genreID = 9, genreName = "Horror" },
            new Genre { genreID = 10, genreName = "Adventure" }
        );

        modelBuilder.Entity<MovieLang>().HasData(
            new MovieLang { languageID = 1, langName = "English" },
            new MovieLang { languageID = 2, langName = "French" },
            new MovieLang { languageID = 3, langName = "Spanish" },
            new MovieLang { languageID = 4, langName = "German" },
            new MovieLang { languageID = 5, langName = "Italian" },
            new MovieLang { languageID = 6, langName = "Japanese" },
            new MovieLang { languageID = 7, langName = "Korean" },
            new MovieLang { languageID = 8, langName = "Portuguese" },
            new MovieLang { languageID = 9, langName = "Turkish" },
            new MovieLang { languageID = 10, langName = "Arabic" }
        );

        modelBuilder.Entity<Movie>().HasData(
            new Movie { movieID = 1, title = "Inception", overview = "A thief enters dreams to steal secrets.", releaseDate = new DateTime(2010, 7, 16), runtimeMinutes = 148, rating = 8.8, directorID = 1, languageID = 1 },
            new Movie { movieID = 2, title = "The Departed", overview = "An undercover cop infiltrates the mob.", releaseDate = new DateTime(2006, 10, 6), runtimeMinutes = 151, rating = 8.5, directorID = 2, languageID = 1 },
            new Movie { movieID = 3, title = "Pulp Fiction", overview = "Interconnected stories of crime in LA.", releaseDate = new DateTime(1994, 10, 14), runtimeMinutes = 154, rating = 8.9, directorID = 3, languageID = 1 },
            new Movie { movieID = 4, title = "Schindlers List", overview = "A businessman saves Jewish lives in WWII.", releaseDate = new DateTime(1993, 12, 15), runtimeMinutes = 195, rating = 9.0, directorID = 4, languageID = 1 },
            new Movie { movieID = 5, title = "Titanic", overview = "A love story aboard the doomed ship.", releaseDate = new DateTime(1997, 12, 19), runtimeMinutes = 194, rating = 7.9, directorID = 5, languageID = 1 },
            new Movie { movieID = 6, title = "Gladiator", overview = "A Roman general seeks revenge.", releaseDate = new DateTime(2000, 5, 5), runtimeMinutes = 155, rating = 8.5, directorID = 6, languageID = 1 },
            new Movie { movieID = 7, title = "Fight Club", overview = "An insomniac forms an underground fight club.", releaseDate = new DateTime(1999, 10, 15), runtimeMinutes = 139, rating = 8.8, directorID = 7, languageID = 1 },
            new Movie { movieID = 8, title = "Dune", overview = "A noble family controls a desert planet.", releaseDate = new DateTime(2021, 10, 22), runtimeMinutes = 155, rating = 8.0, directorID = 8, languageID = 1 },
            new Movie { movieID = 9, title = "Pans Labyrinth", overview = "A girl escapes into a fantasy world.", releaseDate = new DateTime(2006, 10, 11), runtimeMinutes = 118, rating = 8.2, directorID = 9, languageID = 4 },
            new Movie { movieID = 10, title = "The Lord of the Rings", overview = "A hobbit carries a ring to be destroyed.", releaseDate = new DateTime(2001, 12, 19), runtimeMinutes = 178, rating = 8.8, directorID = 10, languageID = 1 }
        );

        modelBuilder.Entity<MovieGenre>().HasData(
            new MovieGenre { movieID = 1, genreID = 3 },
            new MovieGenre { movieID = 1, genreID = 4 },
            new MovieGenre { movieID = 2, genreID = 6 },
            new MovieGenre { movieID = 3, genreID = 6 },
            new MovieGenre { movieID = 4, genreID = 8 },
            new MovieGenre { movieID = 5, genreID = 7 },
            new MovieGenre { movieID = 6, genreID = 1 },
            new MovieGenre { movieID = 7, genreID = 2 },
            new MovieGenre { movieID = 8, genreID = 3 },
            new MovieGenre { movieID = 9, genreID = 5 },
            new MovieGenre { movieID = 10, genreID = 10 }
        );

        modelBuilder.Entity<MovieActor>().HasData(
            new MovieActor { movieID = 1, actorID = 1, charName = "Dom Cobb" },
            new MovieActor { movieID = 2, actorID = 2, charName = "Billy Costigan" },
            new MovieActor { movieID = 3, actorID = 6, charName = "Vincent Vega" },
            new MovieActor { movieID = 4, actorID = 4, charName = "Oskar Schindler" },
            new MovieActor { movieID = 5, actorID = 3, charName = "Rose DeWitt" },
            new MovieActor { movieID = 6, actorID = 2, charName = "Maximus" },
            new MovieActor { movieID = 7, actorID = 6, charName = "Tyler Durden" },
            new MovieActor { movieID = 8, actorID = 1, charName = "Paul Atreides" },
            new MovieActor { movieID = 9, actorID = 5, charName = "Ofelia" },
            new MovieActor { movieID = 10, actorID = 4, charName = "Frodo Baggins" }
        );

        modelBuilder.Entity<User>().HasData(
            new User { userID = 1, username = "admin", email = "admin@mail.com", passwordHash = "hash1", role = "admin" },
            new User { userID = 2, username = "bob", email = "bob@mail.com", passwordHash = "hash2", role = "user" },
            new User { userID = 3, username = "charlie", email = "charlie@mail.com", passwordHash = "hash3", role = "user" },
            new User { userID = 4, username = "diana", email = "diana@mail.com", passwordHash = "hash4", role = "user" },
            new User { userID = 5, username = "eve", email = "eve@mail.com", passwordHash = "hash5", role = "user" },
            new User { userID = 6, username = "frank", email = "frank@mail.com", passwordHash = "hash6", role = "user" },
            new User { userID = 7, username = "grace", email = "grace@mail.com", passwordHash = "hash7", role = "user" },
            new User { userID = 8, username = "henry", email = "henry@mail.com", passwordHash = "hash8", role = "user" },
            new User { userID = 9, username = "iris", email = "iris@mail.com", passwordHash = "hash9", role = "user" },
            new User { userID = 10, username = "jack", email = "jack@mail.com", passwordHash = "hash10", role = "user" }
        );

        modelBuilder.Entity<Review>().HasData(
            new Review { reviewID = 1, content = "Absolutely mind-blowing film!", createdAt = new DateTime(2026, 4, 20), updatedAt = new DateTime(2026, 4, 20), userID = 1, movieID = 1 },
            new Review { reviewID = 2, content = "A masterpiece of storytelling.", createdAt = new DateTime(2026, 4, 20), updatedAt = new DateTime(2026, 4, 20), userID = 2, movieID = 2 },
            new Review { reviewID = 3, content = "Changed the way I see cinema.", createdAt = new DateTime(2026, 4, 20), updatedAt = new DateTime(2026, 4, 20), userID = 3, movieID = 3 },
            new Review { reviewID = 4, content = "Deeply emotional and powerful.", createdAt = new DateTime(2026, 4, 20), updatedAt = new DateTime(2026, 4, 20), userID = 4, movieID = 4 },
            new Review { reviewID = 5, content = "A timeless love story.", createdAt = new DateTime(2026, 4, 20), updatedAt = new DateTime(2026, 4, 20), userID = 5, movieID = 5 },
            new Review { reviewID = 6, content = "Epic action from start to finish.", createdAt = new DateTime(2026, 4, 20), updatedAt = new DateTime(2026, 4, 20), userID = 6, movieID = 6 },
            new Review { reviewID = 7, content = "Dark, twisted, and brilliant.", createdAt = new DateTime(2026, 4, 20), updatedAt = new DateTime(2026, 4, 20), userID = 7, movieID = 7 },
            new Review { reviewID = 8, content = "Visually stunning sci-fi epic.", createdAt = new DateTime(2026, 4, 20), updatedAt = new DateTime(2026, 4, 20), userID = 8, movieID = 8 },
            new Review { reviewID = 9, content = "A beautiful dark fantasy.", createdAt = new DateTime(2026, 4, 20), updatedAt = new DateTime(2026, 4, 20), userID = 9, movieID = 9 },
            new Review { reviewID = 10, content = "The greatest fantasy ever made.", createdAt = new DateTime(2026, 4, 20), updatedAt = new DateTime(2026, 4, 20), userID = 10, movieID = 10 }
        );

        modelBuilder.Entity<Rating>().HasData(
            new Rating { ratingID = 1, score = 9, userID = 1, movieID = 1 },
            new Rating { ratingID = 2, score = 8, userID = 2, movieID = 2 },
            new Rating { ratingID = 3, score = 10, userID = 3, movieID = 3 },
            new Rating { ratingID = 4, score = 9, userID = 4, movieID = 4 },
            new Rating { ratingID = 5, score = 8, userID = 5, movieID = 5 },
            new Rating { ratingID = 6, score = 9, userID = 6, movieID = 6 },
            new Rating { ratingID = 7, score = 10, userID = 7, movieID = 7 },
            new Rating { ratingID = 8, score = 8, userID = 8, movieID = 8 },
            new Rating { ratingID = 9, score = 9, userID = 9, movieID = 9 },
            new Rating { ratingID = 10, score = 10, userID = 10, movieID = 10 }
        );

        modelBuilder.Entity<Watchlist>().HasData(
            new Watchlist { watchlistID = 1, listName = "My Favorites", userID = 1 },
            new Watchlist { watchlistID = 2, listName = "Watch Later", userID = 2 },
            new Watchlist { watchlistID = 3, listName = "Top Picks", userID = 3 },
            new Watchlist { watchlistID = 4, listName = "Classics", userID = 4 },
            new Watchlist { watchlistID = 5, listName = "Action List", userID = 5 },
            new Watchlist { watchlistID = 6, listName = "Drama List", userID = 6 },
            new Watchlist { watchlistID = 7, listName = "Sci-Fi List", userID = 7 },
            new Watchlist { watchlistID = 8, listName = "Fantasy List", userID = 8 },
            new Watchlist { watchlistID = 9, listName = "Crime List", userID = 9 },
            new Watchlist { watchlistID = 10, listName = "All Time Best", userID = 10 }
        );

        modelBuilder.Entity<WatchlistMovie>().HasData(
            new WatchlistMovie { watchlistID = 1, movieID = 1 },
            new WatchlistMovie { watchlistID = 2, movieID = 2 },
            new WatchlistMovie { watchlistID = 3, movieID = 3 },
            new WatchlistMovie { watchlistID = 4, movieID = 4 },
            new WatchlistMovie { watchlistID = 5, movieID = 5 },
            new WatchlistMovie { watchlistID = 6, movieID = 6 },
            new WatchlistMovie { watchlistID = 7, movieID = 7 },
            new WatchlistMovie { watchlistID = 8, movieID = 8 },
            new WatchlistMovie { watchlistID = 9, movieID = 9 },
            new WatchlistMovie { watchlistID = 10, movieID = 10 }
        );
    }
}
