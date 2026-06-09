using Microsoft.AspNetCore.Mvc;

namespace FurnitureStore.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index() => View();

        [Route("Home/Error")]
        public IActionResult Error(int? statusCode = null)
        {
            if (statusCode.HasValue)
            {
                _logger.LogWarning("HTTP error with status code {StatusCode}", statusCode.Value);
            }

            return View();
        }
    }
}
