using FurnitureStore.Models;

namespace FurnitureStore.Services.Interfaces
{
    public interface ICartService
    {
        Task AddToCartAsync(string userId, int productId, int quantity);
        Task<IEnumerable<CartItem>> GetUserCartAsync(string userId);
        Task UpdateQuantityAsync(string userId, int cartItemId, int quantity);
        Task RemoveItemAsync(string userId, int cartItemId);
        Task ClearCartAsync(string userId);
    }
}
