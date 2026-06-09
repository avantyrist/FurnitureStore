namespace FurnitureStore.Repositories.Interfaces
{
    public interface IUnitOfWork
    {
        ICategoryRepository Categories { get; }
        IProductRepository Products { get; }
        IOrderRepository Orders { get; }
        ICartRepository CartItems { get; }
        IWishlistRepository WishlistItems { get; }
        IReviewRepository Reviews { get; }

        Task<int> SaveChangesAsync();
    }
}
