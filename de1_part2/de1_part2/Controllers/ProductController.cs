using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using de1_part2.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
namespace de1_part2.Controllers
{
    public class ProductController : Controller
    {
        //giả lập CSDL
        public static List<Product> products = new List<Product>
        {
            new Product { ProductId = 1, Name = "Product 1", Description = "Description 1", Price = 10.0m, CategoryId = 1 },
            new Product { ProductId = 2, Name = "Product 2", Description = "Description 2", Price = 20.0m, CategoryId = 2 },
            new Product { ProductId = 3, Name = "Product 3", Description = "Description 3", Price = 30.0m, CategoryId = 1 },
            new Product { ProductId = 4, Name = "Product 4", Description = "Description 4", Price = 40.0m, CategoryId = 3 },
            new Product { ProductId = 5, Name = "Product 5", Description = "Description 5", Price = 50.0m, CategoryId = 2 }
        };

        // GET: ProductController
        public ActionResult Index(String searchString)
        {
            var data = from p in products
                       join c in CategoryController.categories on p.CategoryId equals c.CategoryId
                       select new ViewModel.ProductViewModel
                       {
                           ProductId = p.ProductId,
                           Name = p.Name,
                           Description = p.Description,
                           Price = p.Price,
                           CategoryName = c.Name
                       };
            var productList = data.ToList();
            if (!String.IsNullOrEmpty(searchString))
            {
                productList = productList.Where(p => p.Name.Contains(searchString, StringComparison.OrdinalIgnoreCase)).ToList();
            }
            return View(productList);
        }

        // GET: ProductController/Details/5
        public ActionResult Details(int id)
        {
            var product = products.FirstOrDefault(p => p.ProductId == id);
            var category = CategoryController.categories.FirstOrDefault(c => c.CategoryId == product.CategoryId);
            var productViewModel = new ViewModel.ProductViewModel
            {
                ProductId = product.ProductId,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                CategoryName = category.Name
            };
            return View(productViewModel);
        }

        // GET: ProductController/Create
        public ActionResult Create()
        {
            ViewBag.CategoryId = new SelectList(
                CategoryController.categories, "CategoryId", "Name");
            return View();
        }

        // POST: ProductController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Product createproduct)
        {
            if(ModelState.IsValid)
            {
                createproduct.ProductId = products.Max(p => p.ProductId) + 1;
                products.Add(createproduct);
                return RedirectToAction(nameof(Index));
            }
            ViewBag.categoryId = new SelectList(
                CategoryController.categories, "CategoryId", "Name", createproduct.CategoryId);
            return View(createproduct);
        }

        // GET: ProductController/Edit/5
        public ActionResult Edit(int id)
        {
            var product = products.FirstOrDefault(p => p.ProductId == id);
            if(product == null)
            {
                return NotFound();
            }
            ViewBag.CategoryId = new SelectList(
                CategoryController.categories, "CategoryId", "Name", product.CategoryId);
            return View(product);
        }

        // POST: ProductController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Product editproduct)
        {
            if(ModelState.IsValid)
            {
                var product = products.FirstOrDefault(p => p.ProductId == editproduct.ProductId);
                if(editproduct == null)
                {
                    return NotFound();
                }
                product.Name = editproduct.Name;
                product.Description = editproduct.Description;
                product.Price = editproduct.Price;
                product.CategoryId = editproduct.CategoryId;
                return RedirectToAction(nameof(Index));
            }
            return View(editproduct);
        }

        // GET: ProductController/Delete/5
        public ActionResult Delete(int id)
        {
            var product = products.FirstOrDefault(p => p.ProductId == id);
            if(product == null)
            {
                return NotFound();
            }
            var category = CategoryController.categories.FirstOrDefault(c => c.CategoryId == product.CategoryId);
            ViewBag.CategoryName = category?.Name;
            return View(product);
        }

        // POST: ProductController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            var product = products.FirstOrDefault(p => p.ProductId == id);
            if(product == null)
            {
                return NotFound();
            }
            products.Remove(product);
            return RedirectToAction(nameof(Index));
        }
    }
}
