using FurnitureStore.Services.Interfaces;
using FurnitureStore.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace FurnitureStore.Controllers
{
    public class CatalogController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

        public CatalogController(IProductService productService, ICategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index(CatalogFilterViewModel filter)
        {
            var result = await _productService.GetCatalogAsync(filter);
            ViewBag.Categories = await _categoryService.GetAllAsync();
            ViewBag.TotalCount = result.TotalCount;
            ViewBag.Filter = filter;

            return View(result.Items);
        }

        [HttpGet]
        public async Task<IActionResult> SearchSuggestions(string term)
        {
            if (string.IsNullOrWhiteSpace(term))
                return Json(new List<string>());

            var suggestions = await _productService.SearchSuggestionsAsync(term);
            return Json(suggestions);
        }
    }
}
