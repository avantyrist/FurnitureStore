using FurnitureStore.Models;

namespace FurnitureStore.Repositories.Interfaces
{
    public interface ICategoryRepository : IRepository<Category>
    {
        Task<IEnumerable<Category>> GetAllWithChildrenAsync();
    }
}
