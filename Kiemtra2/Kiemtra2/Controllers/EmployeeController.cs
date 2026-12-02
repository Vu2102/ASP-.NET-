using Kiemtra2.Data;
using Kiemtra2.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Kiemtra2.Controllers
{
    public class EmployeeController : Controller
    {
        // GET: EmployeeController
        public ActionResult Index(string? searchString)
        {
            var data = from e in sdata.employees
                       join d in sdata.departments on e.DepartmentId equals d.DepartmentId
                       select new ViewEmployee
                       {
                           EmployeeId = e.EmployeeId,
                           Name = e.Name,
                           Position = e.Position,
                           Salary = e.Salary,
                           DepartmentName = d.DepartmentName
                       };
            if (!string.IsNullOrEmpty(searchString))
            {
                data = data.Where(e => e.Name != null && e.Name.Contains(searchString, StringComparison.OrdinalIgnoreCase));
            }
            return View(data.ToList());
        }

        // GET: EmployeeController/Details/5
        public ActionResult Details(int id)
        {
            var details = sdata.employees.FirstOrDefault(e => e.EmployeeId == id);
            if (details == null)
            {
                return NotFound();
            }
            var category = sdata.departments.FirstOrDefault(d => d.DepartmentId == details.DepartmentId);
            var viewEmployee = new ViewEmployee
            {
                EmployeeId = details.EmployeeId,
                Name = details.Name,
                Position = details.Position,
                Salary = details.Salary,
                DepartmentName = category?.DepartmentName,
            };
            return View(viewEmployee);
        }

        // GET: EmployeeController/Create
        public ActionResult Create()
        {
            ViewBag.DepartmentId = new SelectList(sdata.departments, "DepartmentId", "DepartmentName");
            return View();
        }

        // POST: EmployeeController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Employee employee)
        {
            if (ModelState.IsValid)
            {
                
                employee.EmployeeId = sdata.employees.Count +1;
                sdata.employees.Add(employee);
            }
            ViewBag.DepartmentId = new SelectList(sdata.departments, "DepartmentId", "DepartmentName", employee.DepartmentId);
            return View(employee);
        }

        // GET: EmployeeController/Edit/5
        public ActionResult Edit(int id)
        {
            var edit = sdata.employees.FirstOrDefault(e => e.EmployeeId == id);
            if (edit == null)
            {
                return NotFound();
            }
            ViewBag.DepartmentId = new SelectList(sdata.departments, "DepartmentId", "DepartmentName", edit.DepartmentId);
            return View(edit);
        }

        // POST: EmployeeController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Employee employee)
        {
            if (ModelState.IsValid)
            {
                var editEmployee = sdata.employees.FirstOrDefault(e => e.EmployeeId == employee.EmployeeId);
                if (editEmployee == null)
                {
                    return NotFound();
                }
                editEmployee.EmployeeId = employee.EmployeeId;
                editEmployee.Name = employee.Name;
                editEmployee.Position = employee.Position;
                editEmployee.Salary = employee.Salary;
                editEmployee.DepartmentId = employee.DepartmentId;
                return RedirectToAction(nameof(Index));
            }
            ViewBag.DepartmentId = new SelectList(sdata.departments, "DepartmentId", "DepartmentName", employee.DepartmentId);
            return View(employee);
        }

        // GET: EmployeeController/Delete/5
        public ActionResult Delete(int id)
        {
            var employee = sdata.employees.FirstOrDefault(e => e.EmployeeId == id);
            if (employee == null)
            {
                return NotFound();
            }
            var department = sdata.departments.FirstOrDefault(d => d.DepartmentId == employee.DepartmentId);
            var ViewEmployee = new ViewEmployee
            {
                EmployeeId = employee.EmployeeId,
                Name = employee.Name,
                Position = employee.Position,
                Salary = employee.Salary,
                DepartmentName = department?.DepartmentName
            };
            ViewBag.DepartmentId = new SelectList(sdata.departments, "DepartmentId", "DepartmentName", employee.DepartmentId);
            return View(ViewEmployee);
        }

        // POST: EmployeeController/Delete/5
        [HttpPost,ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            var employee = sdata.employees.FirstOrDefault(e => e.EmployeeId == id);
            if (employee == null)
            {
                return NotFound();
            }
            sdata.employees.Remove(employee);
            return RedirectToAction(nameof(Index));
        }
    }
}
