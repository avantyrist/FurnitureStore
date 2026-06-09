namespace FurnitureStore.Services.Interfaces
{
    public interface IFileService
    {
        Task<string> SaveProductImageAsync(IFormFile file);
        void DeleteProductImage(string imageUrl);
    }
}
