using FurnitureStore.Data;
using FurnitureStore.Repositories.Interfaces;

namespace FurnitureStore.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        public ICategoryRepository Categories { get; }
        public IProductRepository Products { get; }
        public IOrderRepository Orders { get; }
        public ICartRepository CartItems { get; }
        public IWishlistRepository WishlistItems { get; }
        public IReviewRepository Reviews { get; }

        public UnitOfWork(
            ApplicationDbContext context,
            ICategoryRepository categories,
            IProductRepository products,
            IOrderRepository orders,
            ICartRepository cartItems,
            IWishlistRepository wishlistItems,
            IReviewRepository reviews)
        {
            _context = context;
            Categories = categories;
            Products = products;
            Orders = orders;
            CartItems = cartItems;
            WishlistItems = wishlistItems;
            Reviews = reviews;
        }

        public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();
    }
}
