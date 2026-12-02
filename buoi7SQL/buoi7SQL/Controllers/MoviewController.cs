
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using buoi7SQL.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

public class MoviewController : Controller
{
    private readonly buoi7SQLContext _context;

    public MoviewController(buoi7SQLContext context)
    {
        _context = context;
    }

    // GET: MOVIEWS
    public async Task<IActionResult> Index(string searchString, string sapxep, int pageNumber = 1)
    {
        var movieList = _context.Moview.Include(m => m.Genre).AsQueryable();

        if (!string.IsNullOrEmpty(searchString))
        {
            movieList = movieList.Where(m => m.Title.Contains(searchString));
        }
        ViewBag.SearchString = searchString;

        switch (sapxep)
        {
            case "id_asc":
                movieList = movieList.OrderBy(m => m.Id);
                break;
            case "id_desc":
                movieList = movieList.OrderByDescending(m => m.Id);
                break;
            case "name_asc":
                movieList = movieList.OrderBy(m => m.Title);
                break;
            case "name_desc":
                movieList = movieList.OrderByDescending(m => m.Title);
                break;
            default:
                movieList = movieList.OrderBy(m => m.Id);
                break;
        }
        ViewBag.SortOrder = sapxep;

        int pageSize = 2; // Số phim mỗi trang
        int tong_sp = await movieList.CountAsync(); // Tổng số phim
        int tong_so_trang = (int)Math.Ceiling((double)tong_sp / pageSize);
        int start = (pageNumber - 1) * pageSize; // Tính vị trí bắt đầu

        var result = await movieList.Skip(start).Take(pageSize).ToListAsync(); // Lấy bản ghi trang hiện tại

        ViewBag.CurrentPage = pageNumber; // Lưu trang hiện tại
        ViewBag.TotalPages = tong_so_trang; // Lưu tổng số trang

        return View(result);
    }

    // GET: MOVIEWS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var moview = await _context.Moview
            .FirstOrDefaultAsync(m => m.Id == id);
        if (moview == null)
        {
            return NotFound();
        }

        return View(moview);
    }

    // GET: MOVIEWS/Create
    public IActionResult Create()
    {
        ViewBag.GenreId = new SelectList(_context.Genre, "Id", "Name");
        return View();
    }

    // POST: MOVIEWS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Title,ReleaseDate,GenreId,Genre")] Moview moview)
    {
        if (ModelState.IsValid)
        {
            _context.Add(moview);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewBag.GenreId = new SelectList(_context.Genre, "Id", "Name", moview.GenreId);
        return View(moview);
    }

    // GET: MOVIEWS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var moview = await _context.Moview.FindAsync(id);
        if (moview == null)
        {
            return NotFound();
        }
        ViewBag.GenreId = new SelectList(_context.Genre, "Id", "Name", moview.GenreId);
        return View(moview);
    }

    // POST: MOVIEWS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Title,ReleaseDate,GenreId,Genre")] Moview moview)
    {
        if (id != moview.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(moview);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MoviewExists(moview.Id))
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
        ViewBag.GenreId = new SelectList(_context.Genre, "Id", "Name", moview.GenreId);
        return View(moview);
    }

    // GET: MOVIEWS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var moview = await _context.Moview
            .FirstOrDefaultAsync(m => m.Id == id);
        if (moview == null)
        {
            return NotFound();
        }

        return View(moview);
    }

    // POST: MOVIEWS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var moview = await _context.Moview.FindAsync(id);
        if (moview != null)
        {
            _context.Moview.Remove(moview);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool MoviewExists(int? id)
    {
        return _context.Moview.Any(e => e.Id == id);
    }
}
