using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ontapkt2.Data;
using ontapkt2.Models;

namespace ontapkt2.Controllers
{
    public class ProductController : Controller
    {
        // GET: ProductController
        public ActionResult Index(string? searchString)
        {
            var data = from p in seed.Products
                       join c in seed.Categories on p.cid equals c.cid
                       select new ViewProduct
                       {
                           pid = p.pid,
                           pname = p.pname,
                           mota = p.mota,
                           gia = p.gia,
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
            var product = seed.Products.FirstOrDefault(p => p.pid == id);
            var category = seed.Categories.FirstOrDefault(c=> c.cid == product.cid);
            var viewProduct = new ViewProduct
            {
                pid = product.pid,
                pname = product.pname,
                mota = product.mota,
                gia = product.gia,
                cname = category.cname
            };
            return View(viewProduct);
        }

        // GET: ProductController/Create
        public ActionResult Create()
        {
            ViewBag.cid = new SelectList(seed.Categories, "cid", "cname");
            return View();
        }

        // POST: ProductController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Product product)
        {
            if (ModelState.IsValid)
            {
                product.pid = seed.Products.Count + 1;
                seed.Products.Add(product);
                return RedirectToAction(nameof(Index));
            }
            ViewBag.cid = new SelectList(seed.Categories, "cid", "cname");
            return View(product);
        }

        // GET: ProductController/Edit/5
        public ActionResult Edit(int id)
        {
            var product = seed.Products.FirstOrDefault(p => p.pid == id);
            if(product == null)
            {
                return NotFound();
            }
            ViewBag.cid = new SelectList(seed.Categories, "cid", "cname");
            return View(product);
        }

        // POST: ProductController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Product edit)
        {
            if (ModelState.IsValid)
            {
            var editProduct = seed.Products.FirstOrDefault(p => p.pid == edit.pid);
            if ((editProduct == null))
            {
                return NotFound();
            }
                editProduct.pid = edit.pid;
                editProduct.pname = edit.pname;
                editProduct.mota = edit.mota;
                editProduct.gia = edit.gia;
                editProduct.cid = edit.cid;
                return RedirectToAction(nameof(Index));
            }
            ViewBag.cid = new SelectList(seed.Categories, "cid", "cname");
            return View(edit);
        }

        // GET: ProductController/Delete/5
        public ActionResult Delete(int id)
        {
            var product = seed.Products.FirstOrDefault(p => p.pid == id);
            if(product == null)
            {
                return NotFound();
            }
            var category = seed.Categories.FirstOrDefault(c => c.cid == product.cid);
            var viewProduct = new ViewProduct
            {
                pid = product.pid,
                pname = product.pname,
                mota = product.mota,
                gia = product.gia,
                cname = category.cname
            };  
            ViewBag.cid = new SelectList(seed.Categories, "cid", "cname");
            return View(viewProduct);
        }

        // POST: ProductController/Delete/5
        [HttpPost,ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            var product = seed.Products.FirstOrDefault(p => p.pid == id);
            if(product == null)
            {
                return NotFound();
            }
            seed.Products.Remove(product);
            return RedirectToAction(nameof(Index));
        }
    }
}
