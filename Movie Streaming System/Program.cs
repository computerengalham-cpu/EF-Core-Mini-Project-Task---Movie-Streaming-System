using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Movie_Streaming_System;

using (var db = new ApplicationDbContext())
{
    // 1. Ensure initial data (Categories) exists for testing
    if (!db.Categories.Any())
    {
        db.Categories.AddRange(
            new Category { Name = "Action" },
            new Category { Name = "Drama" },
            new Category { Name = "Sci-Fi" }
        );
        db.SaveChanges();
        Console.WriteLine("Seed Data: Mock categories added successfully.");
    }

    // ==========================================
    // Testing CRUD Operations
    // ==========================================

    Console.WriteLine("\n--- [1] Create: Adding New User and Movies ---");

    // Create User
    var user1 = new User { Name = "Elham", Email = "elham@example.com" };
    db.Users.Add(user1);
    db.SaveChanges();
    Console.WriteLine($"User Registered: {user1.Name}");

    // Get ID of the "Action" category to link it with movies
    int actionCategoryId = db.Categories.First(c => c.Name == "Action").Id;

    // Create Movies
    var movie1 = new Movie { Title = "Inception", Description = "A mind-bending thriller", ReleaseYear = 2010, CategoryId = actionCategoryId };
    var movie2 = new Movie { Title = "The Dark Knight", Description = "Batman fights Joker", ReleaseYear = 2008, CategoryId = actionCategoryId };
    db.Movies.AddRange(movie1, movie2);
    db.SaveChanges();
    Console.WriteLine("Movies added successfully!");


    Console.WriteLine("\n--- [2] Read: Displaying All Available Movies ---");
    var allMovies = db.Movies.Include(m => m.Category).ToList();
    foreach (var m in allMovies)
    {
        Console.WriteLine($"- Movie: {m.Title} ({m.ReleaseYear}) | Category: {m.Category.Name}");
    }


    Console.WriteLine("\n--- [3] Watchlist: Adding Movie with Duplicate Prevention ---");
    // Testing initial addition to watchlist
    AddToWatchlist(user1.Id, movie1.Id);

    // Testing duplicate prevention (Bonus Feature)
    AddToWatchlist(user1.Id, movie1.Id);


    Console.WriteLine("\n--- [4] Review: Adding a Movie Review with Validation ---");
    // Testing review addition using the validated method
    AddReviewWithValidation(user1.Id, movie1.Id, "Amazing movie!", 5);

    // Testing failed validation (Uncomment to test if you want)
    // AddReviewWithValidation(user1.Id, movie1.Id, "Bad Rating", 10); 


    Console.WriteLine("\n--- [5] Bonus: Displaying Top Rated Movies ---");
    GetTopRatedMovies();
}


// ==========================================

// Method to add a movie to user watchlist with duplicate check
static void AddToWatchlist(int userId, int movieId)
{
    using var db = new ApplicationDbContext();

    // Check if the movie already exists in the user's watchlist
    bool isAlreadyAdded = db.Watchlists.Any(w => w.UserId == userId && w.MovieId == movieId);

    if (isAlreadyAdded)
    {
        Console.WriteLine(" Warning: This movie is already in your watchlist!");
    }
    else
    {
        var item = new Watchlist { UserId = userId, MovieId = movieId };
        db.Watchlists.Add(item);
        db.SaveChanges();
        Console.WriteLine("Success: Movie added to watchlist.");
    }
}

// Method to add a review with programmatic validation rules
static void AddReviewWithValidation(int userId, int movieId, string comment, int rating)
{
    // 1. Programmatic Validation Check
    if (rating < 1 || rating > 5)
    {
        Console.WriteLine(" Validation Error: Rating must be between 1 and 5 only!");
        return;
    }

    if (string.IsNullOrEmpty(comment))
    {
        Console.WriteLine(" Validation Error: Review comment cannot be empty!");
        return;
    }

    using var db = new ApplicationDbContext();

    var review = new Review
    {
        UserId = userId,
        MovieId = movieId,
        Comment = comment,
        Rating = rating
    };

    db.Reviews.Add(review);
    db.SaveChanges();
    Console.WriteLine($" Success: Review for Movie ID {movieId} added successfully.");
}

// Method to fetch and calculate top-rated movies based on review average
static void GetTopRatedMovies()
{
    using var db = new ApplicationDbContext();
    var topMovies = db.Movies
        .Select(m => new
        {
            m.Title,
            AverageRating = m.Reviews.Any() ? m.Reviews.Average(r => r.Rating) : 0
        })
        .OrderByDescending(m => m.AverageRating)
        .ToList();

    foreach (var m in topMovies)
    {
        Console.WriteLine($"- {m.Title} | Average Rating: {m.AverageRating:F1}/5");
    }
}