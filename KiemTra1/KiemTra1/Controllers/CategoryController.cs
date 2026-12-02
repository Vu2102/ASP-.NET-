using KiemTra1.data;
using KiemTra1.Models;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace KiemTra1.Controllers
{
    public class CategoryController : Controller
    {
        // GET: CategoryController
        public ActionResult Index(string? searchString)
        {
            var data = seeddt.Categories.AsEnumerable();
            if (!string.IsNullOrEmpty(searchString))
            {
                data = data.Where(c => c.cname != null && c.cname.Contains(searchString, StringComparison.OrdinalIgnoreCase));
            }
            return View(data.ToList());
        }

        // GET: CategoryController/Details/5
        public ActionResult Details(int id)
        {
            var category = seeddt.Categories.FirstOrDefault(c => c.cid == id);
            if(category == null)
            {
                return NotFound();
            }
            return View(category);
        }

        // GET: CategoryController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: CategoryController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Category category)
        {
            if (ModelState.IsValid)
            {
                var categories = seeddt.Categories;
                category.cid = categories.Count + 1;
                categories.Add(category);
                return (RedirectToAction(nameof(Index)));
            }
            return View(category);
        }

        // GET: CategoryController/Edit/5
        public ActionResult Edit(int id)
        {
            var editC = seeddt.Categories.FirstOrDefault(c => c.cid == id);
            if(editC == null)
            {
                return NotFound();
            }
            return View(editC);
        }

        // POST: CategoryController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, Category category)
        {
            if (ModelState.IsValid)
            {
                var editC = seeddt.Categories.FirstOrDefault(c => c.cid == id);
                if(editC == null)
                {
                    return NotFound();
                }
                editC.cname = category.cname;
                editC.mota = category.mota;
                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }

        // GET: CategoryController/Delete/5
        public ActionResult Delete(int id)
        {
            var del = seeddt.Categories.FirstOrDefault(c => c.cid == id);
            if(del == null)
            {
                return NotFound();
            }
            return View(del);
        }

        // POST: CategoryController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            seeddt.Categories.RemoveAll(c => c.cid == id);
            return RedirectToAction(nameof(Index));
        }
    }
}
