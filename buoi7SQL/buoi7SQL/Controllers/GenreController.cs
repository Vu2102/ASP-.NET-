
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using buoi7SQL.Models;

public class GenreController : Controller
{
    private readonly buoi7SQLContext _context;

    public GenreController(buoi7SQLContext context)
    {
        _context = context;
    }

    // GET: GENRES
    public async Task<IActionResult> Index(string search, string sapxep, int pageNumber = 1)
    {
        var genreList = _context.Genre.AsQueryable();

        if (!string.IsNullOrEmpty(search))
        {
            genreList = genreList.Where(g => g.Name.Contains(search));
        }
        ViewBag.search = search;

        switch (sapxep)
        {
            case "id_asc":
                genreList = genreList.OrderBy(g => g.Id);
                break;
            case "id_desc":
                genreList = genreList.OrderByDescending(g => g.Id);
                break;
            case "name_asc":
                genreList = genreList.OrderBy(g => g.Name);
                break;
            case "name_desc":
                genreList = genreList.OrderByDescending(g => g.Name);
                break;
            default:
                genreList = genreList.OrderBy(g => g.Id);
                break;
        }
        ViewBag.SortOrder = sapxep;

        int pageSize = 2; // Số thể loại mỗi trang
        int tong_sp = await genreList.CountAsync(); // Tổng số thể loại
        int tong_so_trang = (int)Math.Ceiling((double)tong_sp / pageSize);
        int start = (pageNumber - 1) * pageSize; // Tính vị trí bắt đầu

        var result = await genreList.Skip(start).Take(pageSize).ToListAsync(); // Lấy bản ghi trang hiện tại

        ViewBag.CurrentPage = pageNumber; // Lưu trang hiện tại
        ViewBag.TotalPages = tong_so_trang; // Lưu tổng số trang

        return View(result);
    }

    // GET: GENRES/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var genre = await _context.Genre
            .FirstOrDefaultAsync(m => m.Id == id);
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
    public async Task<IActionResult> Create([Bind("Id,Name,Moviews")] Genre genre)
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
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Name,Moviews")] Genre genre)
    {
        if (id != genre.Id)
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
                if (!GenreExists(genre.Id))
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
            .FirstOrDefaultAsync(m => m.Id == id);
        if (genre == null)
        {
            return NotFound();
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

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool GenreExists(int? id)
    {
        return _context.Genre.Any(e => e.Id == id);
    }
}
