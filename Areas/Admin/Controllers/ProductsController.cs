using FurnitureStore.Services.Interfaces;
using FurnitureStore.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FurnitureStore.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Manager")]
    public class ProductsController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

        public ProductsController(IProductService productService, ICategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index()
        {
            var result = await _productService.GetCatalogAsync(new CatalogFilterViewModel { PageSize = 1000 });
            return View(result.Items);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = await _categoryService.GetAllAsync();
            return View(new ProductCreateEditViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Create(ProductCreateEditViewModel model)
        {
            ViewBag.Categories = await _categoryService.GetAllAsync();
            TempData["Error"] = "Demo admin create form scaffolded. Add create logic as needed.";
            return View(model);
        }
    }
}
