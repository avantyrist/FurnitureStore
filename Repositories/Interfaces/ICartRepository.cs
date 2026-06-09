using FurnitureStore.Models;

namespace FurnitureStore.Repositories.Interfaces
{
    public interface ICartRepository : IRepository<CartItem>
    {
        Task<CartItem?> GetByUserAndProductAsync(string userId, int productId);
        Task<IEnumerable<CartItem>> GetUserCartAsync(string userId);
        Task<CartItem?> GetUserCartItemAsync(string userId, int cartItemId);
    }
}
