using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using webbanmaybay.Models;
using webbanmaybay.Repositories;

namespace webbanmaybay.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductRepository _productRepo;
        private readonly ICategoryRepository _categoryRepo;

        public ProductController(IProductRepository productRepo, ICategoryRepository categoryRepo)
        {
            _productRepo = productRepo;
            _categoryRepo = categoryRepo;
        }

        public IActionResult Index() => View(_productRepo.GetAll());

        public IActionResult Add()
        {
            ViewBag.Categories = new SelectList(_categoryRepo.GetAllCategories(), "Id", "Name");
            return View();
        }

        [HttpPost]
        public IActionResult Add(Product product)
        {
            if (ModelState.IsValid) { _productRepo.Add(product); return RedirectToAction("Index"); }
            ViewBag.Categories = new SelectList(_categoryRepo.GetAllCategories(), "Id", "Name");
            return View(product);
        }

        public IActionResult Update(int id)
        {
            var product = _productRepo.GetById(id);
            if (product == null) return NotFound();
            ViewBag.Categories = new SelectList(_categoryRepo.GetAllCategories(), "Id", "Name", product.CategoryId);
            return View(product);
        }

        [HttpPost]
        public IActionResult Update(Product product)
        {
            if (ModelState.IsValid) { _productRepo.Update(product); return RedirectToAction("Index"); }
            return View(product);
        }

        public IActionResult Delete(int id) => View(_productRepo.GetById(id));

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id) { _productRepo.Delete(id); return RedirectToAction("Index"); }
    }
}
