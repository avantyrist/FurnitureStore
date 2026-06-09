using FurnitureStore.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FurnitureStore.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        public async Task<IActionResult> Details(int id)
        {
            var product = await _productService.GetDetailsAsync(id);
            if (product == null) return NotFound();

            ViewBag.AverageRating = product.Reviews.Any() ? product.Reviews.Average(r => r.Rating) : 0;
            ViewBag.ReviewCount = product.Reviews.Count;

            return View(product);
        }
    }
}
