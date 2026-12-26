using System.Runtime.CompilerServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TP2.Data;
using TP2.Models;

public class MovieController : Controller
{
    private readonly ApplicationDbContext _db;

    public MovieController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var movies = await _db.Movies.AsNoTracking()
        .Include(m => m.Genre)
        .OrderBy(m => m.Name)
        .ToListAsync();
        return View(movies);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();
        var movie = await _db.Movies.AsNoTracking()
        .Include(m => m.Genre)
        .FirstOrDefaultAsync(m => m.Id == id);
        if (movie is null) return NotFound();
        return View(movie);
    }

    public IActionResult Create()
    {
        LoadGenres();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,GenreId")] Movie movie)
    {
        if (!ModelState.IsValid) { LoadGenres(); return View(movie); }
        movie.IsAvailable = true;
        _db.Add(movie);
        await  _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();
        var movie = await _db.Movies.FindAsync(id);
        if (movie is null) return NotFound();
        LoadGenres();
        return View(movie);
    }

    [HttpPatch]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id, Name, GenreId")] Movie movie)
    {
        if (id != movie.Id) return NotFound();
        if (!ModelState.IsValid) { LoadGenres(); return View(movie); }
        _db.Update(movie);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();
        var movie = await _db.Movies.AsNoTracking()
        .Include(m => m.Genre).FirstOrDefaultAsync(m => m.Id == id);
        if (movie is null) return NotFound();
        return View(movie);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var movie = await _db.Movies.FindAsync(id);
        if (movie is not null) _db.Movies.Remove(movie);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private void LoadGenres() =>
        ViewBag.Genres = new SelectList(_db.Genres.AsNoTracking(), "Id", "Name");
}