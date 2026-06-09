using FurnitureStore.Models;
using FurnitureStore.Repositories.Interfaces;
using FurnitureStore.Services.Interfaces;

namespace FurnitureStore.Services
{
    public class WishlistService : IWishlistService
    {
        private readonly IUnitOfWork _unitOfWork;

        public WishlistService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<WishlistItem>> GetUserWishlistAsync(string userId)
            => await _unitOfWork.WishlistItems.GetUserWishlistAsync(userId);

        public async Task ToggleAsync(string userId, int productId)
        {
            var existing = await _unitOfWork.WishlistItems.GetByUserAndProductAsync(userId, productId);
            if (existing == null)
            {
                await _unitOfWork.WishlistItems.AddAsync(new WishlistItem
                {
                    UserId = userId,
                    ProductId = productId
                });
            }
            else
            {
                _unitOfWork.WishlistItems.Remove(existing);
            }

            await _unitOfWork.SaveChangesAsync();
        }
    }
}
