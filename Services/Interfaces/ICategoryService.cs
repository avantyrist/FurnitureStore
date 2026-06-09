using FurnitureStore.Models;

namespace FurnitureStore.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<IEnumerable<Category>> GetAllAsync();
    }
}
