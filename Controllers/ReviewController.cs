using FurnitureStore.Models;
using FurnitureStore.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FurnitureStore.Controllers
{
    [Authorize(Roles = "Customer,Manager,Admin")]
    public class ReviewController : Controller
    {
        private readonly IReviewService _reviewService;
        private readonly UserManager<ApplicationUser> _userManager;

        public ReviewController(IReviewService reviewService, UserManager<ApplicationUser> userManager)
        {
            _reviewService = reviewService;
            _userManager = userManager;
        }

        [HttpPost]
        public async Task<IActionResult> Add(int productId, int rating, string comment)
        {
            var userId = _userManager.GetUserId(User)!;

            var canReview = await _reviewService.CanUserReviewAsync(userId, productId);
            if (!canReview)
            {
                TempData["Error"] = "Отзыв можно оставить только после покупки товара и только один раз.";
                return RedirectToAction("Details", "Product", new { id = productId });
            }

            await _reviewService.AddReviewAsync(productId, userId, rating, comment);
            return RedirectToAction("Details", "Product", new { id = productId });
        }
    }
}
