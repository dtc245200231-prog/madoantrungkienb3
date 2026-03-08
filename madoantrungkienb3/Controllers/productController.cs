using Microsoft.AspNetCore.Mvc;
using bai3.Models;
namespace bai3.Controllers
{
    public class ProductController : Controller
    {
        private static List<Product> _products = new List<Product>
        {
            new Product { Id = 1, Name = "Laptop", Price = 1500, Description = "Powerful laptop" },
            new Product { Id = 2, Name = "Mouse", Price = 25, Description = "Wireless mouse" },
            new Product { Id = 3, Name = "Keyboard", Price = 50, Description = "Mechanical keyboard" }
        };

        // GET: Product
        public IActionResult Index()
        {
            return View(_products);
        }

        // GET: Product/Details/5
        public IActionResult Details(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);

            if (product == null)
                return NotFound();

            return View(product);
        }

        // GET: Product/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Product/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Product newProduct)
        {
            if (!ModelState.IsValid)
                return View(newProduct);

            newProduct.Id = _products.Any() ? _products.Max(p => p.Id) + 1 : 1;

            _products.Add(newProduct);

            return RedirectToAction(nameof(Index));
        }

        // GET: Product/Edit/5
        public IActionResult Edit(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);

            if (product == null)
                return NotFound();

            return View(product);
        }

        // POST: Product/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Product updatedProduct)
        {
            if (!ModelState.IsValid)
                return View(updatedProduct);

            var product = _products.FirstOrDefault(p => p.Id == updatedProduct.Id);

            if (product == null)
                return NotFound();

            product.Name = updatedProduct.Name;
            product.Price = updatedProduct.Price;
            product.Description = updatedProduct.Description;

            return RedirectToAction(nameof(Index));
        }

        // GET: Product/Delete/5
        public IActionResult Delete(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);

            if (product == null)
                return NotFound();

            return View(product);
        }

        // POST: Product/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);

            if (product == null)
                return NotFound();

            _products.Remove(product);

            return RedirectToAction(nameof(Index));
        }
    }
}
