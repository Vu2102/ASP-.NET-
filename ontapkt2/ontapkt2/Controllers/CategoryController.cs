using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ontapkt2.Data;
using ontapkt2.Models;

namespace ontapkt2.Controllers
{
    public class CategoryController : Controller
    {
        // GET: CategoryController
        public ActionResult Index(string? searchString)
        {
            var data = seed.Categories.AsEnumerable();
            if (!string.IsNullOrEmpty(searchString))
            {
                data = data.Where(c => c.cname != null && c.cname.Contains(searchString, StringComparison.OrdinalIgnoreCase));
            }
            return View(data.ToList());
        }

        // GET: CategoryController/Details/5
        public ActionResult Details(int id)
        {
            var details = seed.Categories.FirstOrDefault(c => c.cid == id);
            if(details == null)
            {
                return NotFound();
            }
            return View(details);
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
                var categories = seed.Categories;
                category.cid = categories.Count + 1;
                categories.Add(category);
                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }

        // GET: CategoryController/Edit/5
        public ActionResult Edit(int id)
        {
            var edit = seed.Categories.FirstOrDefault(c => c.cid == id);
            if(edit == null)
            {
                return NotFound();
            }
            return View(edit);
        }

        // POST: CategoryController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, Category category)
        {
            if (ModelState.IsValid)
            {
                var edit = seed.Categories.FirstOrDefault(c => c.cid == id);
                if(edit == null)
                {
                    return NotFound();
                }
                edit.cname = category.cname;
                edit.mota = category.mota;
                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }

        // GET: CategoryController/Delete/5
        public ActionResult Delete(int id)
        {
            var del = seed.Categories.FirstOrDefault(c => c.cid == id);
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
            seed.Categories.RemoveAll(c => c.cid == id);
            return RedirectToAction(nameof(Index));
        }
    }
}
