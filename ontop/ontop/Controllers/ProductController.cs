using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ontop.Data;
using ontop.Models;

namespace ontop.Controllers
{
    public class ProductController : Controller
    {
        // GET: ProductController
        public ActionResult Index(string? searchString)
        {
            var data = from p in seeddata.Products
                       join c in seeddata.Categories on p.CategoryId equals c.CategoryId
                       select new ViewProduct
                       {
                           ProductId = p.ProductId,
                           ProductName = p.ProductName,
                           ProductDescription = p.ProductDescription,
                           ProductPrice = p.ProductPrice,
                           CategoryName = c.CategoryName
                       };
            if (!string.IsNullOrEmpty(searchString))
            {
                data = data.Where(p => p.ProductName != null && p.ProductName.Contains(searchString, StringComparison.OrdinalIgnoreCase));
            }
            return View(data.ToList());
        }

        // GET: ProductController/Details/5
        public ActionResult Details(int id)
        {
            var details = seeddata.Products.FirstOrDefault(p => p.ProductId == id);
            var category = seeddata.Categories.FirstOrDefault(c => c.CategoryId == details.CategoryId);
            var viewProduct = new ViewProduct
            {
                ProductId = details.ProductId,
                ProductName = details.ProductName,
                ProductDescription = details.ProductDescription,
                ProductPrice = details.ProductPrice,
                CategoryName = category.CategoryName
            };
            return View(viewProduct);
        }

        // GET: ProductController/Create
        public ActionResult Create()
        {
            ViewBag.CategoryId = new SelectList(seeddata.Categories, "CategoryId", "CategoryName");
            return View();
        }

        // POST: ProductController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Product product)
        {
            if (ModelState.IsValid)
            {
                product.ProductId = seeddata.Products.Count + 1;
                seeddata.Products.Add(product);
            }
            ViewBag.CategoryId = new SelectList(seeddata.Categories, "CategoryId", "CategoryName");
            return View(product);
        }

        // GET: ProductController/Edit/5
        public ActionResult Edit(int id)
        {
            var edit = seeddata.Products.FirstOrDefault(p => p.ProductId == id);
            if(edit == null)
            {
                return NotFound();
            }
            ViewBag.CategoryId = new SelectList(seeddata.Categories, "CategoryId", "CategoryName");
            return View(edit);
        }

        // POST: ProductController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Product product)
        {
            if (ModelState.IsValid)
            {
                var editProduct = seeddata.Products.FirstOrDefault(p => p.ProductId == product.ProductId);
                if(editProduct == null)
                {
                    return NotFound();
                }
                editProduct.ProductId = product.ProductId;
                editProduct.ProductName = product.ProductName;
                editProduct.ProductDescription = product.ProductDescription;
                editProduct.ProductPrice = product.ProductPrice;
                editProduct.CategoryId = product.CategoryId;
                return RedirectToAction(nameof(Index));
            }
            ViewBag.CategoryId = new SelectList(seeddata.Categories, "CategoryId", "CategoryName");
            return View(product);
        }

        // GET: ProductController/Delete/5
        public ActionResult Delete(int id)
        {
            var product = seeddata.Products.FirstOrDefault(p => p.ProductId == id);
            if(product == null)
            {
                return NotFound();
            }
            var category = seeddata.Categories.FirstOrDefault(c => c.CategoryId == product.CategoryId);
            var viewProduct = new ViewProduct
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                ProductDescription = product.ProductDescription,
                ProductPrice = product.ProductPrice,
                CategoryName = category.CategoryName
            };
            ViewBag.CategoryId = new SelectList(seeddata.Categories, "CategoryId", "CatagoryName");
            return View(viewProduct);
        }

        // POST: ProductController/Delete/5
        [HttpPost,ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            var product = seeddata.Products.FirstOrDefault(p => p.ProductId == id);
            if(product == null)
            {
                return NotFound();
            }
            seeddata.Products.Remove(product);
            return RedirectToAction(nameof(Index));
        }
    }
}
