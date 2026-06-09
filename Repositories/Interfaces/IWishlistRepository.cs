using FurnitureStore.Models;

namespace FurnitureStore.Repositories.Interfaces
{
    public interface IWishlistRepository : IRepository<WishlistItem>
    {
        Task<IEnumerable<WishlistItem>> GetUserWishlistAsync(string userId);
        Task<WishlistItem?> GetByUserAndProductAsync(string userId, int productId);
    }
}
