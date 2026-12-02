using Kiemtra2.Data;
using Kiemtra2.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Kiemtra2.Controllers
{
    public class DepartmentController : Controller
    {
        // GET: DepartmentController
        public ActionResult Index(string? searchString)
        {
            var data = sdata.departments.AsEnumerable();
            if (!string.IsNullOrEmpty(searchString))
            {
                data = data.Where(d => d.DepartmentName != null && d.DepartmentName.Contains(searchString, StringComparison.OrdinalIgnoreCase));
            }
            return View(data);
        }

        // GET: DepartmentController/Details/5
        public ActionResult Details(int id)
        {
            var details = sdata.departments.FirstOrDefault(d => d.DepartmentId == id);
            if (details == null)
            {
                return NotFound();
            }
            return View(details);
        }

        // GET: DepartmentController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: DepartmentController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Department department)
        {
            if (ModelState.IsValid)
            {
                var create = sdata.departments;
                department.DepartmentId = sdata.departments.Count + 1;
                create.Add(department);
                return RedirectToAction(nameof(Index));
            }
            return View(department);
        }

        // GET: DepartmentController/Edit/5
        public ActionResult Edit(int id)
        {
            var edit = sdata.departments.FirstOrDefault(d => d.DepartmentId == id);
            if (edit == null)
            {
                return NotFound();
            }
            return View(edit);
        }

        // POST: DepartmentController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, Department department)
        {
            if (ModelState.IsValid)
            {
                var edit = sdata.departments.FirstOrDefault(d => d.DepartmentId == id);
                if (edit == null)
                {
                    return NotFound();
                }
                edit.DepartmentName = department.DepartmentName;
                edit.Location = department.Location;
                edit.Budget = department.Budget;
                return RedirectToAction(nameof(Index));
            }
            return View(department);
        }

        // GET: DepartmentController/Delete/5
        public ActionResult Delete(int id)
        {
            var del = sdata.departments.FirstOrDefault(d => d.DepartmentId == id);
            if (del == null)
            {
                return NotFound();
            }
            return View(del);
        }

        // POST: DepartmentController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            sdata.departments.RemoveAll(d => d.DepartmentId == id);
            return RedirectToAction(nameof(Index));
        }
    }
}
