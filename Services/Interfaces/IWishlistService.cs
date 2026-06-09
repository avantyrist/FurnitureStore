using FurnitureStore.Models;

namespace FurnitureStore.Services.Interfaces
{
    public interface IWishlistService
    {
        Task<IEnumerable<WishlistItem>> GetUserWishlistAsync(string userId);
        Task ToggleAsync(string userId, int productId);
    }
}
