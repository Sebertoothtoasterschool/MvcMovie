using Microsoft.AspNetCore.Mvc;
using MvcMovie.Models;

namespace MvcMovie.Controllers;

public class MoviesController : Controller
{
    private static readonly List<Movie> Movies =
    [
        new() { Id = 1, Title = "When Harry Met Sally", ReleaseDate = new DateTime(1989, 7, 21), Genre = "Romantic Comedy", Price = 7.99m, Rating = "R" },
        new() { Id = 2, Title = "Ghostbusters", ReleaseDate = new DateTime(1984, 6, 8), Genre = "Comedy", Price = 8.99m, Rating = "PG" },
        new() { Id = 3, Title = "Rio Bravo", ReleaseDate = new DateTime(1959, 4, 15), Genre = "Western", Price = 9.99m, Rating = "PG-13" }
    ];

    public IActionResult Index(string? searchString, string? movieGenre)
    {
        var query = Movies.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(searchString))
            query = query.Where(m => m.Title.Contains(searchString, StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(movieGenre))
            query = query.Where(m => m.Genre.Equals(movieGenre, StringComparison.OrdinalIgnoreCase));

        ViewData["Genres"] = Movies.Select(m => m.Genre).Distinct().Order();
        ViewData["SearchString"] = searchString;
        ViewData["MovieGenre"] = movieGenre;
        return View(query.OrderBy(m => m.Title).ToList());
    }

    public IActionResult Details(int id) => Find(id) is { } movie ? View(movie) : NotFound();

    public IActionResult Create() => View(new Movie { ReleaseDate = DateTime.Today });

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Create(Movie movie)
    {
        if (!ModelState.IsValid) return View(movie);
        movie.Id = Movies.Count == 0 ? 1 : Movies.Max(m => m.Id) + 1;
        Movies.Add(movie);
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Edit(int id) => Find(id) is { } movie ? View(movie) : NotFound();

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Edit(int id, Movie movie)
    {
        if (id != movie.Id) return NotFound();
        if (!ModelState.IsValid) return View(movie);
        var existing = Find(id);
        if (existing is null) return NotFound();
        existing.Title = movie.Title; existing.ReleaseDate = movie.ReleaseDate; existing.Genre = movie.Genre;
        existing.Price = movie.Price; existing.Rating = movie.Rating;
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Delete(int id) => Find(id) is { } movie ? View(movie) : NotFound();

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        var movie = Find(id);
        if (movie is not null) Movies.Remove(movie);
        return RedirectToAction(nameof(Index));
    }

    private static Movie? Find(int id) => Movies.FirstOrDefault(m => m.Id == id);
}
