using KiemTra1.data;
using KiemTra1.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Reflection.Metadata.Ecma335;

namespace KiemTra1.Controllers
{
    public class ProductController : Controller
    {
        // GET: ProductController
        public ActionResult Index(string? searchString)
        {
            var data = from p in seeddt.Products
                       join c in seeddt.Categories on p.cid equals c.cid
                       select new ViewProduct
                       {
                           pid = p.pid,
                           pname = p.pname,
                           gia = p.gia,
                           mota = p.mota,
                           cname = c.cname
                       };
            if (!string.IsNullOrEmpty(searchString))
            {
                data = data.Where(p => p.pname != null && p.pname.Contains(searchString, StringComparison.OrdinalIgnoreCase));
            }

            return View(data.ToList());
        }

        // GET: ProductController/Details/5
        public ActionResult Details(int id)
        {
            var product = seeddt.Products.FirstOrDefault(p => p.pid == id);
            var categories = seeddt.Categories.FirstOrDefault(c => c.cid == product.cid);
            var ViewProduct = new Models.ViewProduct
            {
                pid = product.pid,
                pname = product.pname,
                gia = product.gia,
                mota = product.mota,
                cname = categories.cname
            };
            return View(ViewProduct);
        }

        // GET: ProductController/Create
        public ActionResult Create()
        {
            ViewBag.cid = new SelectList(seeddt.Categories, "cid", "cname");
            return View();
        }

        // POST: ProductController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Product product)
        {
            if (ModelState.IsValid)
            {
                product.pid = seeddt.Products.Count + 1;
                seeddt.Products.Add(product);
                return RedirectToAction(nameof(Index));
            }
            ViewBag.cid = new SelectList(seeddt.Categories, "cid", "cname", product.cid);
            return View(product);
        }

        // GET: ProductController/Edit/5
        public ActionResult Edit(int id)
        {
            var product = seeddt.Products.FirstOrDefault(p => p.pid == id);
            if(product == null)
            {
                return NotFound();
            }
            ViewBag.cid = new SelectList(seeddt.Categories, "cid", "cname", product.cid);
            return View(product);
        }

        // POST: ProductController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Models.Product editProduct)
        {
            if (ModelState.IsValid)
            {
                var product = seeddt.Products.FirstOrDefault(p => p.pid == editProduct.pid);
                if(product == null)
                {
                    return NotFound();
                }
                product.pname = editProduct.pname;
                product.gia = editProduct.gia;
                product.mota = editProduct.mota;
                product.cid = editProduct.cid;
                return RedirectToAction(nameof(Index));
            }
            ViewBag.cid = new SelectList(seeddt.Categories, "cid", "cname", editProduct.cid);
            return View(editProduct);
        }

        // GET: ProductController/Delete/5
        public ActionResult Delete(int id)
        {
            var product = seeddt.Products.FirstOrDefault(p => p.pid == id);
            if(product == null)
            {
                return NotFound();
            }
            var categoris = seeddt.Categories.FirstOrDefault(c => c.cid == product.cid);
            ViewBag.cname = categoris?.cname;
            return View(product);
        }

        // POST: ProductController/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var product = seeddt.Products.FirstOrDefault(p => p.pid == id);
            if(product == null)
            {
                return NotFound();
            }
            seeddt.Products.Remove(product);
            return RedirectToAction(nameof(Index));
        }
    }
}
