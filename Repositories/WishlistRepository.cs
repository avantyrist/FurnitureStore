using FurnitureStore.Data;
using FurnitureStore.Models;
using FurnitureStore.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FurnitureStore.Repositories
{
    public class WishlistRepository : Repository<WishlistItem>, IWishlistRepository
    {
        public WishlistRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<WishlistItem>> GetUserWishlistAsync(string userId)
        {
            return await _context.WishlistItems
                .Where(w => w.UserId == userId)
                .Include(w => w.Product)
                    .ThenInclude(p => p.Images)
                .ToListAsync();
        }

        public async Task<WishlistItem?> GetByUserAndProductAsync(string userId, int productId)
        {
            return await _context.WishlistItems
                .FirstOrDefaultAsync(w => w.UserId == userId && w.ProductId == productId);
        }
    }
}
