
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using buoi6.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

public class MovieController : Controller
{
    private readonly buoi6Context _context;

    public MovieController(buoi6Context context)
    {
        _context = context;
    }

    // GET: MOVIES
    public async Task<IActionResult> Index(
        string? sortOrder,
        string? currentFilter,
        string? searchString,
        int? genreId,
        int? pageNumber)
    {
        ViewData["CurrentSort"] = sortOrder;
        ViewData["TitleSortParm"] = string.IsNullOrEmpty(sortOrder) ? "title_desc" : "";
        ViewData["DateSortParm"] = sortOrder == "Date" ? "date_desc" : "Date";
        ViewData["GenreSortParm"] = sortOrder == "Genre" ? "genre_desc" : "Genre";

        if (searchString != null)
        {
            pageNumber = 1;
        }
        else
        {
            searchString = currentFilter;
        }

        ViewData["CurrentFilter"] = searchString;
        ViewData["CurrentGenreId"] = genreId;
        ViewData["Genres"] = new SelectList(
            await _context.Genre.OrderBy(g => g.Name).ToListAsync(),
            "GenreId",
            "Name",
            genreId);

        var movies = _context.Movie
            .Include(m => m.Genre)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchString))
        {
            var keyword = searchString.Trim();
            movies = movies.Where(m =>
                (m.Title != null && m.Title.Contains(keyword)) ||
                (m.Genre != null && m.Genre.Name != null && m.Genre.Name.Contains(keyword)));
        }

        if (genreId.HasValue)
        {
            movies = movies.Where(m => m.GenreId == genreId.Value);
        }

        movies = sortOrder switch
        {
            "title_desc" => movies.OrderByDescending(m => m.Title),
            "Date" => movies.OrderBy(m => m.ReleaseDate),
            "date_desc" => movies.OrderByDescending(m => m.ReleaseDate),
            "Genre" => movies.OrderBy(m => m.Genre != null ? m.Genre.Name : string.Empty),
            "genre_desc" => movies.OrderByDescending(m => m.Genre != null ? m.Genre.Name : string.Empty),
            _ => movies.OrderBy(m => m.Title)
        };

        const int pageSize = 5;
        return View(await PaginatedList<Movie>.CreateAsync(movies.AsNoTracking(), pageNumber ?? 1, pageSize));
    }

    // GET: MOVIES/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var movie = await _context.Movie
            .Include(m => m.Genre)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (movie == null)
        {
            return NotFound();
        }

        return View(movie);
    }

    // GET: MOVIES/Create
    public IActionResult Create()
    {
        ViewData["GenreId"] = new SelectList(_context.Genre, "GenreId", "Name");
        return View();
    }

    // POST: MOVIES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Title,ReleaseDate,GenreId,Genre")] Movie movie)
    {
        if (ModelState.IsValid)
        {
            _context.Add(movie);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewData["GenreId"] = new SelectList(_context.Genre, "GenreId", "Name", movie.GenreId);
        return View(movie);
    }

    // GET: MOVIES/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var movie = await _context.Movie.FindAsync(id);
        if (movie == null)
        {
            return NotFound();
        }ViewData["GenreId"] = new SelectList(_context.Genre, "GenreId", "Name", movie.GenreId);
        return View(movie);
    }

    // POST: MOVIES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Title,ReleaseDate,GenreId,Genre")] Movie movie)
    {
        if (id != movie.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(movie);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MovieExists(movie.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(movie);
    }

    // GET: MOVIES/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var movie = await _context.Movie
            .Include(m => m.Genre)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (movie == null)
        {
            return NotFound();
        }

        return View(movie);
    }

    // POST: MOVIES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var movie = await _context.Movie.FindAsync(id);
        if (movie != null)
        {
            _context.Movie.Remove(movie);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool MovieExists(int? id)
    {
        return _context.Movie.Any(e => e.Id == id);
    }
}
