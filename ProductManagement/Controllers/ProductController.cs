using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProductManagement.Data;
using ProductManagement.Models;

namespace ProductManagement.Controllers
{
    public class ProductController : Controller
    {
        // INDEX + SEARCH
        public IActionResult Index(string searchString)
        {
            var data = SeedData.Products
                .Select(p => new ProductViewModel
                {
                    ProductId = p.ProductId,
                    ProductName = p.ProductName,
                    Price = p.Price,
                    CategoryId = p.CategoryId,
                    CategoryName = SeedData.Categories
                        .FirstOrDefault(c => c.CategoryId == p.CategoryId)?.CategoryName
                })
                .ToList();

            // SEARCH
            if (!string.IsNullOrEmpty(searchString))
            {
                data = data
                    .Where(p => p.ProductName.ToLower().Contains(searchString.ToLower()))
                    .ToList();
            }

            return View(data);
        }

        // DETAILS
        public IActionResult Details(int id)
        {
            var product = SeedData.Products.FirstOrDefault(p => p.ProductId == id);

            if (product == null)
                return NotFound();

            var category = SeedData.Categories
                .FirstOrDefault(c => c.CategoryId == product.CategoryId);

            ProductViewModel model = new ProductViewModel
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                Price = product.Price,
                CategoryName = category?.CategoryName
            };

            return View(model);
        }

        // CREATE GET
        public IActionResult Create()
        {
            ProductViewModel model = new ProductViewModel();

            model.Categories = SeedData.Categories
                .Select(c => new SelectListItem
                {
                    Value = c.CategoryId.ToString(),
                    Text = c.CategoryName
                }).ToList();

            return View(model);
        }

        // CREATE POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ProductViewModel model)
        {
            if (ModelState.IsValid)
            {
                int newId = SeedData.Products.Max(p => p.ProductId) + 1;

                Product newProduct = new Product
                {
                    ProductId = newId,
                    ProductName = model.ProductName,
                    Price = model.Price,
                    CategoryId = model.CategoryId
                };

                SeedData.Products.Add(newProduct);

                return RedirectToAction(nameof(Index));
            }

            model.Categories = SeedData.Categories
                .Select(c => new SelectListItem
                {
                    Value = c.CategoryId.ToString(),
                    Text = c.CategoryName
                }).ToList();

            return View(model);
        }

        // EDIT GET
        public IActionResult Edit(int id)
        {
            var product = SeedData.Products.FirstOrDefault(p => p.ProductId == id);

            if (product == null)
                return NotFound();

            ProductViewModel model = new ProductViewModel
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                Price = product.Price,
                CategoryId = product.CategoryId,
                Categories = SeedData.Categories
                    .Select(c => new SelectListItem
                    {
                        Value = c.CategoryId.ToString(),
                        Text = c.CategoryName
                    }).ToList()
            };

            return View(model);
        }

        // EDIT POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(ProductViewModel model)
        {
            if (ModelState.IsValid)
            {
                var product = SeedData.Products
                    .FirstOrDefault(p => p.ProductId == model.ProductId);

                if (product == null)
                    return NotFound();

                product.ProductName = model.ProductName;
                product.Price = model.Price;
                product.CategoryId = model.CategoryId;

                return RedirectToAction(nameof(Index));
            }

            model.Categories = SeedData.Categories
                .Select(c => new SelectListItem
                {
                    Value = c.CategoryId.ToString(),
                    Text = c.CategoryName
                }).ToList();

            return View(model);
        }

        // DELETE GET
        public IActionResult Delete(int id)
        {
            var product = SeedData.Products.FirstOrDefault(p => p.ProductId == id);

            if (product == null)
                return NotFound();

            var category = SeedData.Categories
                .FirstOrDefault(c => c.CategoryId == product.CategoryId);

            ProductViewModel model = new ProductViewModel
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                Price = product.Price,
                CategoryName = category?.CategoryName
            };

            return View(model);
        }

        // DELETE POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirm(int ProductId)
        {
            var product = SeedData.Products.FirstOrDefault(p => p.ProductId == ProductId);

            if (product != null)
            {
                SeedData.Products.Remove(product);
            }

            return RedirectToAction(nameof(Index));
        }
    }
}