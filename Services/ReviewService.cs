using FurnitureStore.Models;
using FurnitureStore.Repositories.Interfaces;
using FurnitureStore.Services.Interfaces;

namespace FurnitureStore.Services
{
    public class ReviewService : IReviewService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ReviewService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> CanUserReviewAsync(string userId, int productId)
        {
            var hasPurchased = await _unitOfWork.Reviews.HasUserPurchasedProductAsync(userId, productId);
            var hasReviewed = await _unitOfWork.Reviews.HasUserReviewedAsync(userId, productId);

            return hasPurchased && !hasReviewed;
        }

        public async Task AddReviewAsync(int productId, string userId, int rating, string comment)
        {
            await _unitOfWork.Reviews.AddAsync(new Review
            {
                ProductId = productId,
                UserId = userId,
                Rating = rating,
                Comment = comment
            });

            await _unitOfWork.SaveChangesAsync();
        }
    }
}
