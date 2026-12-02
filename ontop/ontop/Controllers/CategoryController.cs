using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ontop.Data;
using ontop.Models;

namespace ontop.Controllers
{
    public class CategoryController : Controller
    {
        // GET: CategoryController
        public ActionResult Index(string? searchString)
        {
            var data = seeddata.Categories.AsEnumerable();
            if (!string.IsNullOrEmpty(searchString))
            {
                data = data.Where(c => c.CategoryName != null && c.CategoryName.Contains(searchString, StringComparison.OrdinalIgnoreCase));
            }
            return View(data);
        }

        // GET: CategoryController/Details/5
        public ActionResult Details(int id)
        {
            var details = seeddata.Categories.FirstOrDefault(c => c.CategoryId == id);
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
                var create = seeddata.Categories;
                category.CategoryId = seeddata.Categories.Count + 1;
                create.Add(category);
                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }

        // GET: CategoryController/Edit/5
        public ActionResult Edit(int id)
        {
            var edit = seeddata.Categories.FirstOrDefault(c => c.CategoryId == id);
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
                var edit = seeddata.Categories.FirstOrDefault(c => c.CategoryId == id);
                if(edit == null)
                {
                    return NotFound();
                }
                edit.CategoryName = category.CategoryName;
                edit.CategoryDescription = category.CategoryDescription;
                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }

        // GET: CategoryController/Delete/5
        public ActionResult Delete(int id)
        {
            var del = seeddata.Categories.FirstOrDefault(c => c.CategoryId == id);
            if (del == null)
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
            seeddata.Categories.RemoveAll(c => c.CategoryId == id);
            return RedirectToAction(nameof(Index));
        }
    }
}
