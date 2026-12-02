
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using buoi6.Models;

public class GenreController : Controller
{
    private readonly buoi6Context _context;

    public GenreController(buoi6Context context)
    {
        _context = context;
    }

    // GET: GENRES
    public async Task<IActionResult> Index(
        string? sortOrder,
        string? currentFilter,
        string? searchString,
        int? pageNumber)
    {
        ViewData["CurrentSort"] = sortOrder;
        ViewData["NameSortParm"] = string.IsNullOrEmpty(sortOrder) ? "name_desc" : "";

        if (searchString != null)
        {
            pageNumber = 1;
        }
        else
        {
            searchString = currentFilter;
        }

        ViewData["CurrentFilter"] = searchString;

        var genres = _context.Genre.AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchString))
        {
            var keyword = searchString.Trim();
            genres = genres.Where(g => g.Name != null && g.Name.Contains(keyword));
        }

        genres = sortOrder switch
        {
            "name_desc" => genres.OrderByDescending(g => g.Name),
            _ => genres.OrderBy(g => g.Name)
        };

        const int pageSize = 5;
        return View(await PaginatedList<Genre>.CreateAsync(genres.AsNoTracking(), pageNumber ?? 1, pageSize));
    }

    // GET: GENRES/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var genre = await _context.Genre
            .FirstOrDefaultAsync(m => m.GenreId == id);
        if (genre == null)
        {
            return NotFound();
        }

        return View(genre);
    }

    // GET: GENRES/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: GENRES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("GenreId,Name,Movies")] Genre genre)
    {
        if (ModelState.IsValid)
        {
            _context.Add(genre);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(genre);
    }

    // GET: GENRES/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var genre = await _context.Genre.FindAsync(id);
        if (genre == null)
        {
            return NotFound();
        }
        return View(genre);
    }

    // POST: GENRES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("GenreId,Name,Movies")] Genre genre)
    {
        if (id != genre.GenreId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(genre);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!GenreExists(genre.GenreId))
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
        return View(genre);
    }

    // GET: GENRES/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var genre = await _context.Genre
            .FirstOrDefaultAsync(m => m.GenreId == id);
        if (genre == null)
        {
            return NotFound();
        }
        bool hasMovies = await _context.Movie.AnyAsync(m => m.GenreId == id);
        if (hasMovies)
        {
            ViewBag.ErrorMessage = "Không thể xóa thể loại này vì đang có phim thuộc thể loại này!";
        }

        return View(genre);

    }

    // POST: GENRES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var genre = await _context.Genre.FindAsync(id);
        if (genre != null)
        {
            _context.Genre.Remove(genre);
        }
        bool hasMovies = await _context.Movie.AnyAsync(m => m.GenreId == id);
        if (hasMovies)
        {
            ViewBag.ErrorMessage = "Không thể xóa thể loại này vì đang có phim thuộc thể loại này!";
            return View("Delete", genre); // Trả về lại trang Delete và không xóa
        }
        _context.Genre.Remove(genre);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool GenreExists(int? id)
    {
        return _context.Genre.Any(e => e.GenreId == id);
    }
}
