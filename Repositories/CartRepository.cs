using FurnitureStore.Data;
using FurnitureStore.Models;
using FurnitureStore.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FurnitureStore.Repositories
{
    public class CartRepository : Repository<CartItem>, ICartRepository
    {
        public CartRepository(ApplicationDbContext context) : base(context) { }

        public async Task<CartItem?> GetByUserAndProductAsync(string userId, int productId)
        {
            return await _context.CartItems
                .FirstOrDefaultAsync(c => c.UserId == userId && c.ProductId == productId);
        }

        public async Task<IEnumerable<CartItem>> GetUserCartAsync(string userId)
        {
            return await _context.CartItems
                .Where(c => c.UserId == userId)
                .Include(c => c.Product)
                    .ThenInclude(p => p.Images)
                .ToListAsync();
        }

        public async Task<CartItem?> GetUserCartItemAsync(string userId, int cartItemId)
        {
            return await _context.CartItems
                .Include(c => c.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId && c.Id == cartItemId);
        }
    }
}
