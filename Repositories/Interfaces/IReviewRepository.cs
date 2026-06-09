using FurnitureStore.Models;

namespace FurnitureStore.Repositories.Interfaces
{
    public interface IReviewRepository : IRepository<Review>
    {
        Task<bool> HasUserPurchasedProductAsync(string userId, int productId);
        Task<bool> HasUserReviewedAsync(string userId, int productId);
    }
}
