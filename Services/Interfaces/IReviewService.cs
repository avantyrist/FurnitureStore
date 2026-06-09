namespace FurnitureStore.Services.Interfaces
{
    public interface IReviewService
    {
        Task<bool> CanUserReviewAsync(string userId, int productId);
        Task AddReviewAsync(int productId, string userId, int rating, string comment);
    }
}
